namespace InTheCave.Battle.Core
{
    /// <summary>凡人 vs 尸体：出凡人一方 HOPE-1。</summary>
    public sealed class PersonVsCorpseRule : IMatchupRule
    {
        public string RuleId { get { return BattleRuleIds.PersonVsCorpseHopeLoss; } }

        public bool Matches(CardKind playerCard, CardKind enemyCard)
        {
            return (playerCard == CardKind.Person && enemyCard == CardKind.Corpse)
                   || (playerCard == CardKind.Corpse && enemyCard == CardKind.Person);
        }

        public void Apply(BattleEffectContext context, CardKind playerCard, CardKind enemyCard)
        {
            BattleSide personSide = playerCard == CardKind.Person ? BattleSide.Player : BattleSide.Enemy;
            context.AddHopeDelta(personSide, -1, RuleId);
        }
    }
}
