using System;
using InTheCave.Battle.Core;

namespace InTheCave.Battle.DeepSeek
{
    /// <summary>
    /// 解析模型输出。不抛异常：畸形 JSON、缺字段、越界、超大整数都返回 false，
    /// 由 provider 统一回退本地 AI。
    /// </summary>
    public static class DeepSeekDecisionParser
    {
        public static bool TryParseDecision(
            string content,
            BattleAiView view,
            out int index)
        {
            index = 0;

            int parsed;
            if (!TryParseIntField(content, "card_index", out parsed))
            {
                return false;
            }

            if (parsed >= 0 && parsed < view.OwnHand.Count)
            {
                index = parsed;
                return true;
            }
            return false;
        }

        /// <summary>从模型输出中提取形如 "key": 12 的整数，不依赖严格的 JSON 结构。</summary>
        public static bool TryParseIntField(string content, string key, out int value)
        {
            value = 0;
            if (string.IsNullOrEmpty(content)) return false;

            string quotedKey = "\"" + key + "\"";
            int keyIndex = content.IndexOf(quotedKey, StringComparison.Ordinal);
            if (keyIndex < 0) return false;

            int colonIndex = content.IndexOf(':', keyIndex + quotedKey.Length);
            if (colonIndex < 0) return false;

            int cursor = colonIndex + 1;
            while (cursor < content.Length && char.IsWhiteSpace(content[cursor])) cursor++;

            bool negative = false;
            if (cursor < content.Length && content[cursor] == '-')
            {
                negative = true;
                cursor++;
            }

            int start = cursor;
            while (cursor < content.Length && char.IsDigit(content[cursor])) cursor++;
            if (cursor == start) return false;

            if (!int.TryParse(content.Substring(start, cursor - start), out value))
            {
                return false;
            }

            if (negative)
            {
                value = -value;
            }
            return true;
        }
    }
}
