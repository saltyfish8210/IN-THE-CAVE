namespace InTheCave.Battle.Core
{
    /// <summary>孩子 vs 尸体：出孩子一方 HOPE-1，出尸体一方 FAITH-1。</summary>
    public sealed class ChildVsCorpseRule : IMatchupRule
    {
        public string RuleId { get { return BattleRuleIds.ChildVsCorpseHopeLoss; } }

        public bool Matches(CardKind playerCard, CardKind enemyCard)
        {
            return (playerCard == CardKind.Child && enemyCard == CardKind.Corpse)
                   || (playerCard == CardKind.Corpse && enemyCard == CardKind.Child);
        }

        public void Apply(BattleEffectContext context, CardKind playerCard, CardKind enemyCard)
        {
            BattleSide childSide = playerCard == CardKind.Child ? BattleSide.Player : BattleSide.Enemy;
            BattleSide corpseSide = playerCard == CardKind.Corpse ? BattleSide.Player : BattleSide.Enemy;

            context.AddHopeDelta(childSide, -1, RuleId);
            context.AddFaithDelta(corpseSide, -1, RuleId);
        }
    }
}
