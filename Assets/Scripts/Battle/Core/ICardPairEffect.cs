namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 卡牌效果规则。所有效果都在 OnBeforeStrength 中发动/登记（强度计算前）。
    /// 依赖本对胜负的后果通过 CardPairContext 登记，由 PairResolutionRules 在结果确定后应用。
    /// 新增效果只需要实现这个钩子，并注册到 CardEffectRegistry。
    /// </summary>
    public interface ICardPairEffect
    {
        CardEffectKind Kind { get; }

        void OnBeforeStrength(CardPairContext context, BattleSide owner);
    }
}
