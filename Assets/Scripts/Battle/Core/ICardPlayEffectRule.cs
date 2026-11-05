namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 打出阶段改变本回合出牌/牌堆的效果。当前规则表为空，保留为扩展点：
    /// 需要“弃牌重抽 / 替换出牌”这类效果时实现此接口并注册到 CardEffectCatalog，
    /// 不需要改引擎。
    /// </summary>
    public interface ICardPlayEffectRule : IBattleRule
    {
        string DisplayName { get; }
        bool Matches(CardKind card);
        bool CanTrigger(CardKind ownCard, CardKind opponentCard);
        void Apply(BattleEffectContext context, BattleSide owner, CardKind card);
    }
}
