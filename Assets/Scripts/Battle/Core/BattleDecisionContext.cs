using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 给外部 AI（例如 DeepSeek）的完整决策上下文。
    /// 隐藏信息字段默认也会被填充，是否发送由 provider 自己决定；
    /// 本地 BattleAi 只使用 BattleAiView 的公开信息。
    /// </summary>
    public sealed class BattleDecisionContext
    {
        public BattleSide Side;
        public int RoundNumber;
        public int TurnNumber;
        public int TurnsPerRound;

        public int OwnHope;
        public int OwnFaith;
        public int OpponentHope;
        public int OpponentFaith;

        public IReadOnlyList<CardKind> OwnHand;
        public IReadOnlyList<CardKind> OwnDeck;
        public IReadOnlyList<CardKind> OwnPlayed;
        public IReadOnlyList<CardKind> OwnDiscards;
        public int OwnDrawPileCount;

        public IReadOnlyList<CardKind> OpponentDeck;
        public IReadOnlyList<CardKind> OpponentPlayed;
        public IReadOnlyList<CardKind> OpponentDiscards;
        public int OpponentHandCount;

        // Hidden information (only sent to an external AI when explicitly enabled).
        public IReadOnlyList<CardKind> OwnDrawPile;
        public IReadOnlyList<CardKind> OpponentHand;
        public IReadOnlyList<CardKind> OpponentDrawPile;
    }
}
