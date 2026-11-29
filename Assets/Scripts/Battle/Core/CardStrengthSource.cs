namespace InTheCave.Battle.Core
{
    /// <summary>卡牌强度来源。数值已序列化到 CardDefinitionSO，只能追加，不能重排。</summary>
    public enum CardStrengthSource
    {
        Constant = 0,
        CurrentHope = 1,
        CurrentFaith = 2
    }
}
