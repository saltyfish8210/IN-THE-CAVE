namespace InTheCave.Battle.Core
{
    /// <summary>巨佛：打出者 FAITH+1。</summary>
    public sealed class GiantBuddhaSelfFaithGainRule : ICardSelfEffectRule
    {
        public string RuleId { get { return BattleRuleIds.GiantBuddhaSoloFaithGain; } }

        public bool Matches(CardKind card)
        {
            return card == CardKind.GiantBuddha;
        }

        public void Apply(BattleEffectContext context, BattleSide owner, CardKind card)
        {
            context.AddFaithDelta(owner, 1, RuleId);
        }
    }
}
