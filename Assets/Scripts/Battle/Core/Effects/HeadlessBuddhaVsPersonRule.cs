namespace InTheCave.Battle.Core
{
    /// <summary>佛首 vs 凡人：出凡人一方 FAITH-1。</summary>
    public sealed class HeadlessBuddhaVsPersonRule : IMatchupRule
    {
        public string RuleId { get { return BattleRuleIds.HeadlessBuddhaVsPersonFaithLoss; } }

        public bool Matches(CardKind playerCard, CardKind enemyCard)
        {
            return (playerCard == CardKind.HeadlessBuddha && enemyCard == CardKind.Person)
                   || (playerCard == CardKind.Person && enemyCard == CardKind.HeadlessBuddha);
        }

        public void Apply(BattleEffectContext context, CardKind playerCard, CardKind enemyCard)
        {
            BattleSide personSide = playerCard == CardKind.Person ? BattleSide.Player : BattleSide.Enemy;
            context.AddFaithDelta(personSide, -1, RuleId);
        }
    }
}
