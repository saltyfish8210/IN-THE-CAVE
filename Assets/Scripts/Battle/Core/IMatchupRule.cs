namespace InTheCave.Battle.Core
{
    /// <summary>两张最终牌之间的组合效果。新增组合只需注册一条规则。</summary>
    public interface IMatchupRule : IBattleRule
    {
        bool Matches(CardKind playerCard, CardKind enemyCard);
        void Apply(BattleEffectContext context, CardKind playerCard, CardKind enemyCard);
    }
}
