using System;

namespace InTheCave.Battle.Core
{
    /// <summary>新规则常量：5/5 资源、每局 3 张、逐对 -2/-1、无局末 FAITH-1。</summary>
    public sealed class BattleConfig
    {
        public BattleConfig(
            int maxHope = 5,
            int maxFaith = 5,
            int startingHope = 5,
            int startingFaith = 5,
            int handSize = 3,
            int deckSize = 5,
            int pairLoserFaithLoss = 2,
            int pairTieFaithLoss = 1,
            int faithDepletionHopeCost = 1)
        {
            if (maxHope < 1) throw new ArgumentOutOfRangeException(nameof(maxHope));
            if (maxFaith < 1) throw new ArgumentOutOfRangeException(nameof(maxFaith));

            MaxHope = maxHope;
            MaxFaith = maxFaith;
            StartingHope = Math.Min(Math.Max(0, startingHope), maxHope);
            StartingFaith = Math.Min(Math.Max(0, startingFaith), maxFaith);
            HandSize = Math.Max(1, handSize);
            DeckSize = Math.Max(HandSize, deckSize);
            PairLoserFaithLoss = Math.Max(0, pairLoserFaithLoss);
            PairTieFaithLoss = Math.Max(0, pairTieFaithLoss);
            FaithDepletionHopeCost = Math.Max(0, faithDepletionHopeCost);
        }

        public int MaxHope { get; }
        public int MaxFaith { get; }
        public int StartingHope { get; }
        public int StartingFaith { get; }
        public int HandSize { get; }
        public int DeckSize { get; }
        public int PairLoserFaithLoss { get; }
        public int PairTieFaithLoss { get; }
        public int FaithDepletionHopeCost { get; }

        /// <summary>每局配对数 = 手牌数；保留这个别名让 UI/AI 语义清楚。</summary>
        public int PairsPerRound { get { return HandSize; } }

        public static BattleConfig Default { get; } = new BattleConfig();
    }
}
