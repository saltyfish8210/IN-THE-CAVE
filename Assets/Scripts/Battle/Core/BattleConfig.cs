using System;

namespace InTheCave.Battle.Core
{
    /// <summary>规则常量。不可变；测试/自定义对局可用构造函数覆盖。</summary>
    public sealed class BattleConfig
    {
        public BattleConfig(
            int maxHope = 3,
            int maxFaith = 3,
            int startingHope = 2,
            int startingFaith = 3,
            int handSize = 3,
            int turnsPerRound = 3,
            int minDeckSize = 4,
            int roundEndFaithLoss = 1)
        {
            MaxHope = maxHope;
            MaxFaith = maxFaith;
            StartingHope = Math.Min(startingHope, maxHope);
            StartingFaith = Math.Min(startingFaith, maxFaith);
            HandSize = handSize;
            TurnsPerRound = turnsPerRound;
            MinDeckSize = minDeckSize;
            RoundEndFaithLoss = Math.Max(0, roundEndFaithLoss);
        }

        public int MaxHope { get; }
        public int MaxFaith { get; }
        public int StartingHope { get; }
        public int StartingFaith { get; }
        public int HandSize { get; }
        public int TurnsPerRound { get; }
        public int MinDeckSize { get; }

        /// <summary>每局结束时双方额外损失的 FAITH；0 表示关闭。</summary>
        public int RoundEndFaithLoss { get; }

        public static BattleConfig Default { get; } = new BattleConfig();
    }
}
