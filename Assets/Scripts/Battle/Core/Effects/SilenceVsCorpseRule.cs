namespace InTheCave.Battle.Core
{
    /// <summary>安宁 vs 尸体：出尸体的一方 FAITH+2（与尸体自损 -1 叠加，净 +1）。</summary>
    public sealed class SilenceVsCorpseRule : IMatchupRule
    {
        public string RuleId { get { return BattleRuleIds.SilenceVsCorpseGain; } }

        public bool Matches(CardKind playerCard, CardKind enemyCard)
        {
            return (playerCard == CardKind.Silence && enemyCard == CardKind.Corpse)
                   || (playerCard == CardKind.Corpse && enemyCard == CardKind.Silence);
        }

        public void Apply(BattleEffectContext context, CardKind playerCard, CardKind enemyCard)
        {
            BattleSide corpseSide = playerCard == CardKind.Corpse ? BattleSide.Player : BattleSide.Enemy;
            context.AddFaithDelta(corpseSide, 2, RuleId);
        }
    }
}
