namespace InTheCave.Battle.Core
{
    /// <summary>卡牌效果类型。数值已序列化到 CardDefinitionSO，只能追加，不能重排。</summary>
    public enum CardEffectKind
    {
        None = 0,
        CorpseBeatsBuddhaClass = 1,
        ChildLosesToCorpse = 2,
        CaveSwapPairResult = 3,
        HeadlessBuddhaOpponentFaithLoss = 4,
        PeaceReduceBaseFaithLoss = 5,
        GiantBuddhaFaithBeforeStrength = 6,
        Resolute = 7
    }
}
