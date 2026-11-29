using System;
using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>本地 AI 可见的公开信息：双方手牌都公开，但没有对手顺序。</summary>
    public sealed class BattleAiView
    {
        public BattleAiView(
            BattleSide side,
            int roundNumber,
            IReadOnlyList<CardKind> ownHand,
            IReadOnlyList<CardKind> opponentHand,
            int ownHope,
            int ownFaith,
            int opponentHope,
            int opponentFaith,
            IReadOnlyList<CardKind> ownDeck,
            IReadOnlyList<CardKind> opponentDeck,
            int ownResolutePlays = 0,
            int opponentResolutePlays = 0)
        {
            Side = side;
            RoundNumber = roundNumber;
            OwnHand = ownHand ?? new List<CardKind>();
            OpponentHand = opponentHand ?? new List<CardKind>();
            OwnHope = ownHope;
            OwnFaith = ownFaith;
            OpponentHope = opponentHope;
            OpponentFaith = opponentFaith;
            OwnDeck = ownDeck ?? new List<CardKind>();
            OpponentDeck = opponentDeck ?? new List<CardKind>();
            OwnResolutePlays = ownResolutePlays;
            OpponentResolutePlays = opponentResolutePlays;
        }

        public BattleSide Side { get; }
        public int RoundNumber { get; }
        public IReadOnlyList<CardKind> OwnHand { get; }
        public IReadOnlyList<CardKind> OpponentHand { get; }
        public int OwnHope { get; }
        public int OwnFaith { get; }
        public int OpponentHope { get; }
        public int OpponentFaith { get; }
        public IReadOnlyList<CardKind> OwnDeck { get; }
        public IReadOnlyList<CardKind> OpponentDeck { get; }
        public int OwnResolutePlays { get; }
        public int OpponentResolutePlays { get; }
    }
}
