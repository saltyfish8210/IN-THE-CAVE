namespace InTheCave.Battle.Core
{
    public enum BattleEventType
    {
        BattleStarted = 0,
        RoundStarted = 1,
        HandDealt = 2,
        TurnStarted = 3,
        CardCommitted = 4,
        CardsRevealed = 5,
        RuleApplied = 6,
        ResourceChanged = 7,
        FaithDepleted = 8,
        FaithOverflowed = 9,
        TurnResolved = 10,
        RoundEnded = 11,
        BattleEnded = 12,
        CardInteraction = 13,
        RoundEndFaithLoss = 14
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
            int turn = 0,
            BattleSide side = BattleSide.Player,
            CardKind? card = null,
            CardKind? otherCard = null,
            int hopeDelta = 0,
            int faithDelta = 0,
            string ruleId = null,
            BattleOutcome outcome = BattleOutcome.None,
            string message = null)
        {
            Type = type;
            Visibility = visibility;
            Round = round;
            Turn = turn;
            Side = side;
            Card = card;
            OtherCard = otherCard;
            HopeDelta = hopeDelta;
            FaithDelta = faithDelta;
            RuleId = ruleId;
            Outcome = outcome;
            Message = message;
        }

        public BattleEventType Type { get; private set; }
        public BattleEventVisibility Visibility { get; private set; }
        public int Round { get; private set; }
        public int Turn { get; private set; }
        public BattleSide Side { get; private set; }
        public CardKind? Card { get; private set; }
        public CardKind? OtherCard { get; private set; }
        public int HopeDelta { get; private set; }
        public int FaithDelta { get; private set; }
        public string RuleId { get; private set; }
        public BattleOutcome Outcome { get; private set; }
        public string Message { get; private set; }
    }
}
