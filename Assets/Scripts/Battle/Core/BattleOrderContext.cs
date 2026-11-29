using System;
using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 给外部 AI（DeepSeek）的顺序决策上下文。双方手牌公开，顺序永远隐藏；
    /// 不包含任何对手顺序/隐藏手牌字段。
    /// </summary>
    public sealed class BattleOrderContext
    {
        public BattleOrderContext(
            BattleSide side,
            int roundNumber,
            int handSize,
            int maxHope,
            int maxFaith,
            int ownHope,
            int ownFaith,
            int opponentHope,
            int opponentFaith,
            IReadOnlyList<CardKind> ownHand,
            IReadOnlyList<CardKind> opponentHand,
            IReadOnlyList<CardKind> ownDeck,
            IReadOnlyList<CardKind> opponentDeck,
            int ownResolutePlays = 0,
            int opponentResolutePlays = 0)
        {
            Side = side;
            RoundNumber = roundNumber;
            HandSize = handSize;
            MaxHope = maxHope;
            MaxFaith = maxFaith;
            OwnHope = ownHope;
            OwnFaith = ownFaith;
            OpponentHope = opponentHope;
            OpponentFaith = opponentFaith;
            OwnHand = ownHand ?? new List<CardKind>();
            OpponentHand = opponentHand ?? new List<CardKind>();
            OwnDeck = ownDeck ?? new List<CardKind>();
            OpponentDeck = opponentDeck ?? new List<CardKind>();
            OwnResolutePlays = ownResolutePlays;
            OpponentResolutePlays = opponentResolutePlays;
        }

        public BattleSide Side { get; }
        public int RoundNumber { get; }
        public int HandSize { get; }
        public int MaxHope { get; }
        public int MaxFaith { get; }
        public int OwnHope { get; }
        public int OwnFaith { get; }
        public int OpponentHope { get; }
        public int OpponentFaith { get; }
        public IReadOnlyList<CardKind> OwnHand { get; }
        public IReadOnlyList<CardKind> OpponentHand { get; }
        public IReadOnlyList<CardKind> OwnDeck { get; }
        public IReadOnlyList<CardKind> OpponentDeck { get; }
        public int OwnResolutePlays { get; }
        public int OpponentResolutePlays { get; }
    }
}
