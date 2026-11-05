namespace InTheCave.Battle.Core
{
    /// <summary>凡人 vs 凡人：双方 FAITH-1（与各自的单独效果叠加）。</summary>
    public sealed class PersonVsPersonRule : IMatchupRule
    {
        public string RuleId { get { return BattleRuleIds.PersonVsPersonBase; } }

        public bool Matches(CardKind playerCard, CardKind enemyCard)
        {
            return playerCard == CardKind.Person && enemyCard == CardKind.Person;
        }

        public void Apply(BattleEffectContext context, CardKind playerCard, CardKind enemyCard)
        {
            context.AddFaithDelta(BattleSide.Player, -1, RuleId);
            context.AddFaithDelta(BattleSide.Enemy, -1, RuleId);
        }
    }
}
