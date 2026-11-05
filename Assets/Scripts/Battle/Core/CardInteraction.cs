namespace InTheCave.Battle.Core
{
    /// <summary>一次“打出时改变对手牌”的结果，用于事件日志。</summary>
    public sealed class CardInteraction
    {
        public CardInteraction(
            BattleSide target,
            CardKind discarded,
            CardKind? drawn,
            string ruleId,
            string displayName,
            string message)
        {
            Target = target;
            Discarded = discarded;
            Drawn = drawn;
            RuleId = ruleId;
            DisplayName = displayName;
            Message = message;
        }

        public BattleSide Target { get; }
        public CardKind Discarded { get; }
        public CardKind? Drawn { get; }
        public string RuleId { get; }
        public string DisplayName { get; }
        public string Message { get; }
    }
}
