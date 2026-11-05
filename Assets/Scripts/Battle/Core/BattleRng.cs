using System;
using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 确定性随机数（xorshift64*）。不使用 UnityEngine.Random / System.Random，
    /// 保证同一 seed 与同一操作序列得到完全一致的结果。
    /// </summary>
    public sealed class BattleRng
    {
        private const ulong GoldenGamma = 0x9E3779B97F4A7C15UL;

        private ulong _state;

        public BattleRng(ulong seed)
        {
            _state = seed == 0UL ? GoldenGamma : seed;
        }

        /// <summary>从战斗种子派生互不影响的随机流（1=玩家，2=敌人）。</summary>
        public static BattleRng Derive(int seed, int streamId)
        {
            ulong mixed = SplitMix64(unchecked((ulong)(uint)seed) + unchecked((ulong)streamId * GoldenGamma));
            return new BattleRng(mixed);
        }

        public ulong NextULong()
        {
            ulong x = _state;
            x ^= x >> 12;
            x ^= x << 25;
            x ^= x >> 27;
            _state = x;
            return unchecked(x * 0x2545F4914F6CDD1DUL);
        }

        public int NextInt(int maxExclusive)
        {
            if (maxExclusive <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive));
            }
            return (int)(NextULong() % (ulong)maxExclusive);
        }

        /// <summary>Fisher-Yates 洗牌。</summary>
        public void Shuffle<T>(IList<T> list)
        {
            if (list == null) throw new ArgumentNullException(nameof(list));
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = NextInt(i + 1);
                T tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }

        private static ulong SplitMix64(ulong x)
        {
            x += GoldenGamma;
            x = unchecked((x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL);
            x = unchecked((x ^ (x >> 27)) * 0x94D049BB133111EBUL);
            return x ^ (x >> 31);
        }
    }
}
