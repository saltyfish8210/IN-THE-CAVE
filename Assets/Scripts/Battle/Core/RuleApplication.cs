namespace InTheCave.Battle.Core
{
    /// <summary>一条规则效果，用于汇总和日志。</summary>
    public sealed class RuleApplication
    {
        public RuleApplication(string ruleId, BattleSide target, int hopeDelta, int faithDelta)
        {
            RuleId = ruleId;
            Target = target;
            HopeDelta = hopeDelta;
            FaithDelta = faithDelta;
        }

        public string RuleId { get; private set; }
        public BattleSide Target { get; private set; }
        public int HopeDelta { get; private set; }
        public int FaithDelta { get; private set; }
    }
}
