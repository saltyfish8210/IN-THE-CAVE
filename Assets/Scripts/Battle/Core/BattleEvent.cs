namespace InTheCave.Battle.Core
{
    public enum BattleEventType
    {
        BattleStarted = 0,
        RoundStarted = 1,
        HandsDealt = 2,
        OrderLocked = 3,
        OrdersRevealed = 4,
        PairResolved = 5,
        ResourceChanged = 6,
        FaithDepleted = 7,
        RoundEnded = 8,
        BattleEnded = 9
    }

    public enum BattleEventVisibility
    {
        Public = 0,
        PlayerOnly = 1,
        EnemyOnly = 2
    }

    /// <summary>引擎向表现层推送的结构化事件。</summary>
    public sealed class BattleEvent
    {
        public BattleEvent(
            BattleEventType type,
            BattleEventVisibility visibility = BattleEventVisibility.Public,
            int round = 0,
            int pair = 0,
            BattleSide side = BattleSide.Player,
            CardKind? card = null,
            CardKind? otherCard = null,
            int hopeDelta = 0,
            int faithDelta = 0,
            BattleOutcome outcome = BattleOutcome.None,
            string message = null)
        {
            Type = type;
            Visibility = visibility;
            Round = round;
            Pair = pair;
            Side = side;
            Card = card;
            OtherCard = otherCard;
            HopeDelta = hopeDelta;
            FaithDelta = faithDelta;
            Outcome = outcome;
            Message = message;
        }

        public BattleEventType Type { get; private set; }
        public BattleEventVisibility Visibility { get; private set; }
        public int Round { get; private set; }
        public int Pair { get; private set; }
        public BattleSide Side { get; private set; }
        public CardKind? Card { get; private set; }
        public CardKind? OtherCard { get; private set; }
        public int HopeDelta { get; private set; }
        public int FaithDelta { get; private set; }
        public BattleOutcome Outcome { get; private set; }
        public string Message { get; private set; }
    }
}
