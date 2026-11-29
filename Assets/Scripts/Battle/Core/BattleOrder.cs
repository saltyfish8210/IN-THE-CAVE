using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>校验“手牌索引排列”：长度、范围、无重复。</summary>
    public static class BattleOrder
    {
        public static bool IsValid(IReadOnlyList<int> order, int handCount)
        {
            if (order == null || handCount <= 0 || order.Count != handCount)
            {
                return false;
            }

            bool[] seen = new bool[handCount];
            for (int i = 0; i < order.Count; i++)
            {
                int index = order[i];
                if (index < 0 || index >= handCount || seen[index])
                {
                    return false;
                }
                seen[index] = true;
            }
            return true;
        }

        public static void Validate(IReadOnlyList<int> order, int handCount, string parameterName = "order")
        {
            if (order == null)
            {
                throw new System.ArgumentNullException(parameterName);
            }
            if (handCount <= 0 || order.Count != handCount)
            {
                throw new System.ArgumentException(
                    "Order length must equal hand size (" + handCount + ").", parameterName);
            }

            bool[] seen = new bool[handCount];
            for (int i = 0; i < order.Count; i++)
            {
                int index = order[i];
                if (index < 0 || index >= handCount)
                {
                    throw new System.ArgumentException(
                        "Order index out of range: " + index + ".", parameterName);
                }
                if (seen[index])
                {
                    throw new System.ArgumentException(
                        "Order contains duplicate index: " + index + ".", parameterName);
                }
                seen[index] = true;
            }
        }

        public static IReadOnlyList<int> Copy(IReadOnlyList<int> order)
        {
            if (order == null) return new List<int>().AsReadOnly();
            return new List<int>(order).AsReadOnly();
        }

        private static readonly Dictionary<int, IReadOnlyList<int[]>> PermutationCache =
            new Dictionary<int, IReadOnlyList<int[]>>();

        /// <summary>枚举 0..count-1 的所有排列；3 张牌 = 6 种。结果缓存复用。</summary>
        public static IReadOnlyList<int[]> EnumeratePermutations(int count)
        {
            if (count <= 0)
            {
                return new List<int[]>().AsReadOnly();
            }

            lock (PermutationCache)
            {
                IReadOnlyList<int[]> cached;
                if (PermutationCache.TryGetValue(count, out cached))
                {
                    return cached;
                }

                List<int[]> results = new List<int[]>();
                BuildPermutations(count, new int[count], new bool[count], 0, results);
                IReadOnlyList<int[]> readOnly = results.AsReadOnly();
                PermutationCache[count] = readOnly;
                return readOnly;
            }
        }

        private static void BuildPermutations(
            int count,
            int[] current,
            bool[] used,
            int depth,
            List<int[]> output)
        {
            if (depth == count)
            {
                output.Add((int[])current.Clone());
                return;
            }

            for (int i = 0; i < count; i++)
            {
                if (used[i]) continue;
                used[i] = true;
                current[depth] = i;
                BuildPermutations(count, current, used, depth + 1, output);
                used[i] = false;
            }
        }
    }
}
