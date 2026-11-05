namespace InTheCave.Battle.Core
{
    /// <summary>孩子 vs 佛像：出孩子的一方 FAITH+1。</summary>
    public sealed class ChildVsStatueRule : IMatchupRule
    {
        public string RuleId { get { return BattleRuleIds.ChildVsStatueGain; } }

        public bool Matches(CardKind playerCard, CardKind enemyCard)
        {
            return (playerCard == CardKind.Child && enemyCard == CardKind.Statue)
                   || (playerCard == CardKind.Statue && enemyCard == CardKind.Child);
        }

        public void Apply(BattleEffectContext context, CardKind playerCard, CardKind enemyCard)
        {
            BattleSide childSide = playerCard == CardKind.Child ? BattleSide.Player : BattleSide.Enemy;
            context.AddFaithDelta(childSide, 1, RuleId);
        }
    }
}
