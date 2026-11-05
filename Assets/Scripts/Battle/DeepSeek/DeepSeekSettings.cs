using System;

namespace InTheCave.Battle.DeepSeek
{
    /// <summary>
    /// DeepSeek 连接配置。不可变；API Key 不进入日志/ToString。
    /// 规则效果与卡牌描述由 Core 的 catalog 提供，这里只负责连接参数。
    /// </summary>
    public sealed class DeepSeekSettings
    {
        public const string DefaultEndpoint = "https://api.deepseek.com/chat/completions";
        public const string DefaultModel = "deepseek-chat";
        public const float DefaultTimeoutSeconds = 15f;
        public const float MaxTimeoutSeconds = 25f;

        private DeepSeekSettings(
            string apiKey,
            string model,
            string endpoint,
            float timeoutSeconds,
            bool includeHiddenInformation)
        {
            ApiKey = apiKey ?? string.Empty;
            Model = model;
            Endpoint = endpoint;
            TimeoutSeconds = timeoutSeconds;
            IncludeHiddenInformation = includeHiddenInformation;
        }

        public string ApiKey { get; }
        public string Model { get; }
        public string Endpoint { get; }
        public float TimeoutSeconds { get; }
        public bool IncludeHiddenInformation { get; }

        public static bool TryCreate(
            string apiKey,
            string model,
            string endpoint,
            float timeoutSeconds,
            bool includeHiddenInformation,
            out DeepSeekSettings settings,
            out string error)
        {
            settings = null;

            string resolvedEndpoint = string.IsNullOrEmpty(endpoint) ? DefaultEndpoint : endpoint;
            if (!IsAllowedEndpoint(resolvedEndpoint, out error))
            {
                return false;
            }

            string resolvedModel = string.IsNullOrEmpty(model) ? DefaultModel : model;
            float resolvedTimeout = SanitizeTimeout(timeoutSeconds);

            settings = new DeepSeekSettings(
                apiKey,
                resolvedModel,
                resolvedEndpoint,
                resolvedTimeout,
                includeHiddenInformation);
            error = null;
            return true;
        }

        public static float SanitizeTimeout(float seconds)
        {
            if (float.IsNaN(seconds) || float.IsInfinity(seconds) || seconds <= 0f)
            {
                return DefaultTimeoutSeconds;
            }
            return seconds > MaxTimeoutSeconds ? MaxTimeoutSeconds : seconds;
        }

        public static bool IsAllowedEndpoint(string endpoint, out string error)
        {
            Uri uri;
            if (!Uri.TryCreate(endpoint, UriKind.Absolute, out uri))
            {
                error = "DeepSeek endpoint must be an absolute URI.";
                return false;
            }

            if (uri.Scheme == Uri.UriSchemeHttps)
            {
                error = null;
                return true;
            }

            if (uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback)
            {
                error = null;
                return true;
            }

            error = "DeepSeek endpoint must use https (http is only allowed for localhost).";
            return false;
        }

        public override string ToString()
        {
            return "DeepSeekSettings(model=" + Model
                   + ", endpoint=" + Endpoint
                   + ", timeout=" + TimeoutSeconds
                   + ", includeHidden=" + IncludeHiddenInformation + ")";
        }
    }
}
