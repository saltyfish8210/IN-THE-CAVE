namespace InTheCave.Battle.Core
{
    /// <summary>蠢货：打出者让对手 FAITH+1（对打出者不利）。</summary>
    public sealed class FoolOpponentFaithGainRule : ICardSelfEffectRule
    {
        public string RuleId { get { return BattleRuleIds.FoolSoloOpponentFaithGain; } }

        public bool Matches(CardKind card)
        {
            return card == CardKind.Fool;
        }

        public void Apply(BattleEffectContext context, BattleSide owner, CardKind card)
        {
            BattleSide opponent = owner == BattleSide.Player ? BattleSide.Enemy : BattleSide.Player;
            context.AddFaithDelta(opponent, 1, RuleId);
        }
    }
}
