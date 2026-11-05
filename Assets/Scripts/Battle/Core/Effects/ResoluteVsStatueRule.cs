namespace InTheCave.Battle.Core
{
    /// <summary>坚定 vs 佛像：出佛像一方 FAITH-1。</summary>
    public sealed class ResoluteVsStatueRule : IMatchupRule
    {
        public string RuleId { get { return BattleRuleIds.ResoluteVsStatueFaithLoss; } }

        public bool Matches(CardKind playerCard, CardKind enemyCard)
        {
            return (playerCard == CardKind.Resolute && enemyCard == CardKind.Statue)
                   || (playerCard == CardKind.Statue && enemyCard == CardKind.Resolute);
        }

        public void Apply(BattleEffectContext context, CardKind playerCard, CardKind enemyCard)
        {
            BattleSide statueSide = playerCard == CardKind.Statue ? BattleSide.Player : BattleSide.Enemy;
            context.AddFaithDelta(statueSide, -1, RuleId);
        }
    }
}
