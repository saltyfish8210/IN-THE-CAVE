using System;
using System.Collections.Generic;
using InTheCave.Battle.Core;

namespace InTheCave.Battle.DeepSeek
{
    /// <summary>
    /// 解析模型输出的 {"order":[a,b,c]}。严格校验长度、范围、无重复；
    /// 任何畸形/越界/重复都返回 false，由 provider 回退本地 AI。
    /// 保持纯 C#（DeepSeek asmdef noEngineReferences，不能用 JsonUtility）。
    /// </summary>
    public static class DeepSeekDecisionParser
    {
        public static bool TryParseOrder(string content, int handCount, out int[] order)
        {
            order = null;
            if (string.IsNullOrEmpty(content) || handCount <= 0)
            {
                return false;
            }

            int keyIndex = content.IndexOf("\"order\"", StringComparison.Ordinal);
            if (keyIndex < 0)
            {
                return false;
            }

            int colonIndex = content.IndexOf(':', keyIndex + 7);
            if (colonIndex < 0)
            {
                return false;
            }

            int openIndex = content.IndexOf('[', colonIndex + 1);
            if (openIndex < 0)
            {
                return false;
            }

            List<int> values = new List<int>();
            int cursor = openIndex + 1;
            bool closed = false;

            while (cursor < content.Length)
            {
                char c = content[cursor];

                if (char.IsWhiteSpace(c) || c == ',')
                {
                    cursor++;
                    continue;
                }

                if (c == ']')
                {
                    closed = true;
                    break;
                }

                if (c == '-')
                {
                    return false;
                }

                if (!char.IsDigit(c))
                {
                    return false;
                }

                int start = cursor;
                while (cursor < content.Length && char.IsDigit(content[cursor]))
                {
                    cursor++;
                }

                int value;
                if (!int.TryParse(content.Substring(start, cursor - start), out value))
                {
                    return false;
                }
                values.Add(value);
            }

            if (!closed || values.Count != handCount)
            {
                return false;
            }

            int[] parsed = values.ToArray();
            if (!BattleOrder.IsValid(parsed, handCount))
            {
                return false;
            }

            order = parsed;
            return true;
        }
    }
}
