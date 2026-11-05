namespace InTheCave.Battle.Core
{
    /// <summary>尸体：打出者 FAITH-1。</summary>
    public sealed class CorpseSelfFaithLossRule : ICardSelfEffectRule
    {
        public string RuleId { get { return BattleRuleIds.CorpseSoloFaithLoss; } }

        public bool Matches(CardKind card)
        {
            return card == CardKind.Corpse;
        }

        public void Apply(BattleEffectContext context, BattleSide owner, CardKind card)
        {
            context.AddFaithDelta(owner, -1, RuleId);
        }
    }
}
