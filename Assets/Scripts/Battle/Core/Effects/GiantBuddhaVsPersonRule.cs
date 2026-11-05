namespace InTheCave.Battle.Core
{
    /// <summary>巨佛 vs 凡人：出凡人一方 FAITH+1。</summary>
    public sealed class GiantBuddhaVsPersonRule : IMatchupRule
    {
        public string RuleId { get { return BattleRuleIds.GiantBuddhaVsPersonFaithGain; } }

        public bool Matches(CardKind playerCard, CardKind enemyCard)
        {
            return (playerCard == CardKind.GiantBuddha && enemyCard == CardKind.Person)
                   || (playerCard == CardKind.Person && enemyCard == CardKind.GiantBuddha);
        }

        public void Apply(BattleEffectContext context, CardKind playerCard, CardKind enemyCard)
        {
            BattleSide personSide = playerCard == CardKind.Person ? BattleSide.Player : BattleSide.Enemy;
            context.AddFaithDelta(personSide, 1, RuleId);
        }
    }
}
