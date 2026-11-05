using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// AI 可见的公开信息。刻意不包含对手手牌和牌堆顺序，结构上防止作弊。
    /// 新增卡牌通过 CardAiProfile 参与决策，不需要扩展这个视图。
    /// </summary>
    public sealed class BattleAiView
    {
        public BattleAiView(
            IReadOnlyList<CardKind> ownHand,
            IReadOnlyList<CardKind> opponentDeckComposition,
            IReadOnlyList<CardKind> opponentPlayedCards,
            IReadOnlyList<CardKind> opponentPublicDiscards)
        {
            OwnHand = ownHand ?? new List<CardKind>();
            OpponentDeckComposition = opponentDeckComposition ?? new List<CardKind>();
            OpponentPlayedCards = opponentPlayedCards ?? new List<CardKind>();
            OpponentPublicDiscards = opponentPublicDiscards ?? new List<CardKind>();
        }

        public IReadOnlyList<CardKind> OwnHand { get; }
        public IReadOnlyList<CardKind> OpponentDeckComposition { get; }
        public IReadOnlyList<CardKind> OpponentPlayedCards { get; }
        public IReadOnlyList<CardKind> OpponentPublicDiscards { get; }
    }
}
