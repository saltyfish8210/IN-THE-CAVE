using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using InTheCave.Battle.Core;
using InTheCave.Battle.DeepSeek;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// DeepSeek 驱动的敌人顺序决策 transport。
/// 每局一次请求；失败/超时/非法响应都回退本地 ChooseOrder。
/// API Key 只从环境变量或 persistentDataPath/deepseek_key.txt 读取。
/// </summary>
public sealed class DeepSeekBattleAiProvider : MonoBehaviour, IBattleDecisionProvider
{
    [Serializable]
    public class ChatMessage
    {
        public string role;
        public string content;
    }

    [Serializable]
    public class ResponseFormat
    {
        public string type;
    }

    [Serializable]
    public class ChatRequest
    {
        public string model;
        public ChatMessage[] messages;
        public float temperature;
        public ResponseFormat response_format;
    }

    [Serializable]
    public class Choice
    {
        public ChatMessage message;
    }

    [Serializable]
    public class ChatResponse
    {
        public Choice[] choices;
    }

    private DeepSeekSettings _settings;
    private IBattleDecisionProvider _fallback;
    private CardCatalog _cards;
    private BattleConfig _config;
    private BattleEnemyAiProfile _profile;
    private string _systemPrompt;
    private bool _enabled;
    private bool _fallbackNotified;

    public string DisplayName
    {
        get { return "DeepSeek (connected)"; }
    }

    public event Action<string> Notice;

    public static string KeyFilePath
    {
        get { return Path.Combine(Application.persistentDataPath, "deepseek_key.txt"); }
    }

    public static string ResolveApiKey()
    {
        string key = Environment.GetEnvironmentVariable("DEEPSEEK_API_KEY");
        if (!string.IsNullOrEmpty(key))
        {
            return key.Trim();
        }

        try
        {
            if (File.Exists(KeyFilePath))
            {
                return File.ReadAllText(KeyFilePath).Trim();
            }
        }
        catch (Exception exception)
        {
            Debug.LogWarning("[DeepSeek] Failed to read key file: " + exception.Message);
        }

        return string.Empty;
    }

    public void Initialize(
        DeepSeekSettings settings,
        IBattleDecisionProvider fallback,
        CardCatalog cards = null,
        BattleConfig config = null,
        BattleEnemyAiProfile profile = null)
    {
        _settings = settings;
        _cards = cards ?? CardCatalog.Default;
        _config = config ?? BattleConfig.Default;
        _profile = profile;
        _fallback = fallback ?? new LocalBattleAiProvider(
            _cards, _config, CardEffectRegistry.Default, 0, _profile);
        _systemPrompt = DeepSeekPromptBuilder.BuildSystemPrompt(_cards, _config, _profile);
        _enabled = settings != null && !string.IsNullOrEmpty(settings.ApiKey);
        _fallbackNotified = false;

        if (!_enabled)
        {
            Debug.LogWarning("[DeepSeek] No API key found; using local AI fallback. "
                             + "Set DEEPSEEK_API_KEY or write the key to " + KeyFilePath);
        }
        else
        {
            Debug.Log("[DeepSeek] Enabled. " + settings);
        }
    }

    public void RequestOrderDecision(
        BattleAiView publicView,
        BattleOrderContext context,
        Action<IReadOnlyList<int>> onDecided)
    {
        if (!_enabled)
        {
            NotifyFallback("not configured");
            _fallback.RequestOrderDecision(publicView, context, onDecided);
            return;
        }

        StartCoroutine(RequestDecision(publicView, context, onDecided));
    }

    private IEnumerator RequestDecision(
        BattleAiView publicView,
        BattleOrderContext context,
        Action<IReadOnlyList<int>> onDecided)
    {
        string userPrompt = DeepSeekPromptBuilder.BuildUserPrompt(context, _cards);
        string body = BuildRequestBody(userPrompt);

        int handCount = publicView.OwnHand.Count;
        int[] decision = ToOrder(BattleAi.ChooseOrder(
            publicView, _config, _cards, CardEffectRegistry.Default, null, _profile), handCount);
        bool parsed = false;
        string parsedContent = null;

        using (UnityWebRequest request = new UnityWebRequest(_settings.Endpoint, UnityWebRequest.kHttpVerbPOST))
        {
            request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Authorization", "Bearer " + _settings.ApiKey);
            request.timeout = Mathf.Max(1, Mathf.RoundToInt(_settings.TimeoutSeconds));

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning("[DeepSeek] request failed (" + request.responseCode + "): "
                                 + request.error + " -> local AI fallback");
                NotifyFallback("request failed");
            }
            else
            {
                try
                {
                    string content = ExtractContent(request.downloadHandler.text);
                    int[] order;
                    if (!string.IsNullOrEmpty(content)
                        && DeepSeekDecisionParser.TryParseOrder(content, handCount, out order))
                    {
                        decision = order;
                        parsed = true;
                        parsedContent = content;
                    }
                    else
                    {
                        Debug.LogWarning("[DeepSeek] invalid order '" + Truncate(content)
                                         + "' -> local AI fallback");
                        NotifyFallback("invalid response");
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("[DeepSeek] response parse failed: " + exception.Message
                                     + " -> local AI fallback");
                    NotifyFallback("parse failed");
                }
            }
        }

        if (parsed)
        {
            Debug.Log("[DeepSeek] order=" + JoinOrder(decision)
                      + " response=" + Truncate(parsedContent));
        }

        if (onDecided != null) onDecided(decision);
    }

    private string BuildRequestBody(string userPrompt)
    {
        ChatRequest payload = new ChatRequest
        {
            model = _settings.Model,
            messages = new[]
            {
                new ChatMessage { role = "system", content = _systemPrompt },
                new ChatMessage { role = "user", content = userPrompt }
            },
            temperature = 0f,
            response_format = new ResponseFormat { type = "json_object" }
        };

        return JsonUtility.ToJson(payload);
    }

    private static string ExtractContent(string responseJson)
    {
        ChatResponse response = JsonUtility.FromJson<ChatResponse>(responseJson);
        if (response != null && response.choices != null && response.choices.Length > 0
            && response.choices[0].message != null)
        {
            return response.choices[0].message.content;
        }
        return null;
    }

    private static int[] ToOrder(IReadOnlyList<int> order, int handCount)
    {
        if (order != null && order.Count == handCount)
        {
            int[] copy = new int[order.Count];
            for (int i = 0; i < order.Count; i++) copy[i] = order[i];
            if (BattleOrder.IsValid(copy, handCount)) return copy;
        }

        int[] identity = new int[handCount];
        for (int i = 0; i < handCount; i++) identity[i] = i;
        return identity;
    }

    private static string JoinOrder(int[] order)
    {
        StringBuilder sb = new StringBuilder("[");
        for (int i = 0; i < order.Length; i++)
        {
            if (i > 0) sb.Append(",");
            sb.Append(order[i]);
        }
        sb.Append("]");
        return sb.ToString();
    }

    /// <summary>每场战斗只提示一次，避免每回合刷屏。</summary>
    private void NotifyFallback(string reason)
    {
        if (_fallbackNotified)
        {
            return;
        }
        _fallbackNotified = true;

        Action<string> handler = Notice;
        if (handler != null)
        {
            handler("DeepSeek unavailable (" + reason + ") — using local AI.");
        }
    }

    private static string Truncate(string value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        return value.Length <= 160 ? value : value.Substring(0, 160) + "...";
    }
}
