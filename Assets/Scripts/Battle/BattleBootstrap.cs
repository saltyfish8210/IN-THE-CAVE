using System;
using System.Collections.Generic;
using InTheCave.Battle.Content;
using InTheCave.Battle.Core;
using InTheCave.Battle.DeepSeek;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// cardbattle 场景的组合根：解析 BattleRequest，创建 Engine / View / FlowController。
/// 具体规则在 InTheCave.Battle.Core，这里不写任何规则。
/// </summary>
public class BattleBootstrap : MonoBehaviour
{
    [Header("Content")]
    [Tooltip("策划可编辑的卡牌目录；留空则使用代码内置目录")]
    [SerializeField] private CardCatalogSO cardCatalog;

    [Header("Enemy Data")]
    [SerializeField] private BattleEnemyCatalogSO enemyCatalog;

    [Header("Enemy AI")]
    [Tooltip("开启后使用 DeepSeek 决策；没有 API Key 时自动回退到本地 AI")]
    [SerializeField] private bool useDeepSeekAi = false;
    [SerializeField] private string deepSeekModel = "deepseek-chat";
    [SerializeField] private string deepSeekEndpoint = "https://api.deepseek.com/chat/completions";
    [SerializeField] private float deepSeekTimeoutSeconds = 15f;

    [Header("Debug (used when there is no story battle request)")]
    [SerializeField] private bool forceDebugRequest = false;
    [SerializeField] private string debugEnemyId = "the stupid";
    [SerializeField] private int debugSeed = 12345;
    [SerializeField] private bool debugAutoPlay = false;

    private void Start()
    {
        try
        {
            StartBattle();
        }
        catch (Exception exception)
        {
            Debug.LogError("[Battle] Failed to start battle: " + exception);
            ReturnToMap();
        }
    }

    private CardCatalog _cards;
    private CardVisualCatalog _visuals;

    private void StartBattle()
    {
        ResolveCardContent();

        BattleSetup setup = CreateSetup();
        Debug.Log("[Battle] seed=" + setup.Seed
                  + " enemy=" + setup.EnemyId
                  + " storyMode=" + setup.StoryMode
                  + " playerDeck=" + setup.PlayerDeck.Length
                  + " enemyDeck=" + setup.EnemyDeck.Length);

        BattleEngine engine = CreateEngine(setup);
        BattleView view = CreateView(setup, engine.Config);
        IBattleDecisionProvider enemyProvider = BuildEnemyProvider(
            setup.Seed, setup.EnemyAiProfile, setup.EnemyId);

        BattleFlowController flow = gameObject.AddComponent<BattleFlowController>();
        flow.Initialize(
            engine, view, new BattleResultReporter(setup.StoryMode),
            enemyProvider, debugAutoPlay, setup.EnemyAiProfile);
        flow.Begin();
    }

    /// <summary>把 SO 内容转换成 Core 目录；缺失/非法配置只降级，不阻断战斗。</summary>
    private void ResolveCardContent()
    {
        _cards = CardCatalog.Default;
        _visuals = CardVisualCatalog.Default;

        if (cardCatalog == null)
        {
            Debug.Log("[Battle] No CardCatalogSO assigned; using code defaults.");
        }
        else
        {
            CardCatalogBuildResult result = cardCatalog.Build();
            foreach (string error in result.Errors)
            {
                Debug.LogError("[Battle] Card catalog: " + error);
            }
            foreach (string warning in result.Warnings)
            {
                Debug.LogWarning("[Battle] Card catalog: " + warning);
            }

            _cards = result.Catalog;
            _visuals = CardVisualCatalog.From(cardCatalog);
        }

        IReadOnlyList<string> issues = BattleCatalogValidator.Validate(
            _cards, CardEffectRegistry.Default);
        foreach (string issue in issues)
        {
            Debug.LogWarning("[Battle] Catalog validation: " + issue);
        }
    }

    private BattleSetup CreateSetup()
    {
        BattleRequest request = GameState.Instance != null ? GameState.Instance.battleRequest : null;
        return BattleRequestResolver.Resolve(
            request, forceDebugRequest, debugEnemyId, debugSeed, enemyCatalog);
    }

    private BattleEngine CreateEngine(BattleSetup setup)
    {
        return new BattleEngine(
            BattleConfig.Default,
            setup.Seed,
            setup.PlayerDeck,
            setup.EnemyDeck,
            setup.EnemyName,
            _cards,
            CardEffectRegistry.Default);
    }

    private BattleView CreateView(BattleSetup setup, BattleConfig config)
    {
        return BattleView.Create(
            transform,
            new BattleViewContext(
                config.HandSize,
                setup.EnemyName,
                setup.IsFinal,
                setup.PlayerDeck,
                setup.EnemyDeck,
                _cards,
                _visuals,
                config));
    }

    private static void ReturnToMap()
    {
        if (SceneTransition.Instance != null)
        {
            SceneTransition.Instance.LoadScene(SceneNames.Map);
        }
        else
        {
            SceneManager.LoadScene(SceneNames.Map);
        }
    }

    private IBattleDecisionProvider BuildEnemyProvider(
        int seed,
        BattleEnemyAiProfile profile,
        string enemyId)
    {
        LocalBattleAiProvider local = new LocalBattleAiProvider(
            _cards, BattleConfig.Default, CardEffectRegistry.Default, seed, profile);

        bool isStupid = string.Equals(
            enemyId, BattleContent.DefaultEnemyId, StringComparison.OrdinalIgnoreCase);
        if (!isStupid)
        {
            if (useDeepSeekAi)
            {
                Debug.Log("[Battle] DeepSeek personality is only enabled for the stupid; "
                          + "using local AI for " + enemyId + ".");
            }
            return local;
        }

        if (!useDeepSeekAi)
        {
            return local;
        }

        string apiKey = DeepSeekBattleAiProvider.ResolveApiKey();
        if (string.IsNullOrEmpty(apiKey))
        {
            Debug.LogWarning("[Battle] DeepSeek AI requested but no API key found. "
                             + "Set DEEPSEEK_API_KEY or write it to "
                             + DeepSeekBattleAiProvider.KeyFilePath + ". Falling back to local AI.");
            return local;
        }

        DeepSeekSettings settings;
        string error;
        if (!DeepSeekSettings.TryCreate(
                apiKey,
                deepSeekModel,
                deepSeekEndpoint,
                deepSeekTimeoutSeconds,
                out settings,
                out error))
        {
            Debug.LogWarning("[Battle] Invalid DeepSeek settings: " + error + ". Falling back to local AI.");
            return local;
        }

        DeepSeekBattleAiProvider deepSeek = gameObject.AddComponent<DeepSeekBattleAiProvider>();
        deepSeek.Initialize(settings, local, _cards, BattleConfig.Default, profile);
        return deepSeek;
    }
}
