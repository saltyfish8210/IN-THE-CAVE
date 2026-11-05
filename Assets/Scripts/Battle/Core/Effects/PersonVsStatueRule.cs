namespace InTheCave.Battle.Core
{
    /// <summary>凡人 vs 佛像：出凡人一方 FAITH+1。</summary>
    public sealed class PersonVsStatueRule : IMatchupRule
    {
        public string RuleId { get { return BattleRuleIds.PersonVsStatueGain; } }

        public bool Matches(CardKind playerCard, CardKind enemyCard)
        {
            return (playerCard == CardKind.Person && enemyCard == CardKind.Statue)
                   || (playerCard == CardKind.Statue && enemyCard == CardKind.Person);
        }

        public void Apply(BattleEffectContext context, CardKind playerCard, CardKind enemyCard)
        {
            BattleSide personSide = playerCard == CardKind.Person ? BattleSide.Player : BattleSide.Enemy;
            context.AddFaithDelta(personSide, 1, RuleId);
        }
    }
}
