namespace InTheCave.Battle.Core
{
    /// <summary>打出时对自己生效的效果（如尸体 FAITH-1、黑暗 FAITH-1 并让对手 FAITH-2）。</summary>
    public interface ICardSelfEffectRule : IBattleRule
    {
        bool Matches(CardKind card);
        void Apply(BattleEffectContext context, BattleSide owner, CardKind card);
    }
}
