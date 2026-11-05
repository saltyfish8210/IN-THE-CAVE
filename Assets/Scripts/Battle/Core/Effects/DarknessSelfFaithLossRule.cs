namespace InTheCave.Battle.Core
{
    /// <summary>黑暗：打出者 FAITH-1，对方 FAITH-2。</summary>
    public sealed class DarknessSelfFaithLossRule : ICardSelfEffectRule
    {
        public string RuleId { get { return BattleRuleIds.DarknessSoloFaithLoss; } }

        public bool Matches(CardKind card)
        {
            return card == CardKind.Darkness;
        }

        public void Apply(BattleEffectContext context, BattleSide owner, CardKind card)
        {
            context.AddFaithDelta(owner, -1, RuleId);

            BattleSide opponent = owner == BattleSide.Player ? BattleSide.Enemy : BattleSide.Player;
            context.AddFaithDelta(opponent, -2, RuleId);
        }
    }
}
