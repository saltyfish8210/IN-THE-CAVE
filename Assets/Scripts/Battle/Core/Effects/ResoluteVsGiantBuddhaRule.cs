namespace InTheCave.Battle.Core
{
    /// <summary>坚定 vs 巨佛：出巨佛一方 FAITH-2。</summary>
    public sealed class ResoluteVsGiantBuddhaRule : IMatchupRule
    {
        public string RuleId { get { return BattleRuleIds.ResoluteVsGiantBuddhaFaithLoss; } }

        public bool Matches(CardKind playerCard, CardKind enemyCard)
        {
            return (playerCard == CardKind.Resolute && enemyCard == CardKind.GiantBuddha)
                   || (playerCard == CardKind.GiantBuddha && enemyCard == CardKind.Resolute);
        }

        public void Apply(BattleEffectContext context, CardKind playerCard, CardKind enemyCard)
        {
            BattleSide giantSide = playerCard == CardKind.GiantBuddha ? BattleSide.Player : BattleSide.Enemy;
            context.AddFaithDelta(giantSide, -2, RuleId);
        }
    }
}
