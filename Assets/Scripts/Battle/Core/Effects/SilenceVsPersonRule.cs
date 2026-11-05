namespace InTheCave.Battle.Core
{
    /// <summary>安宁 vs 凡人：出凡人一方 FAITH+2。</summary>
    public sealed class SilenceVsPersonRule : IMatchupRule
    {
        public string RuleId { get { return BattleRuleIds.SilenceVsPersonGain; } }

        public bool Matches(CardKind playerCard, CardKind enemyCard)
        {
            return (playerCard == CardKind.Silence && enemyCard == CardKind.Person)
                   || (playerCard == CardKind.Person && enemyCard == CardKind.Silence);
        }

        public void Apply(BattleEffectContext context, CardKind playerCard, CardKind enemyCard)
        {
            BattleSide personSide = playerCard == CardKind.Person ? BattleSide.Player : BattleSide.Enemy;
            context.AddFaithDelta(personSide, 2, RuleId);
        }
    }
}
