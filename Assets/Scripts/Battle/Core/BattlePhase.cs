namespace InTheCave.Battle.Core
{
    /// <summary>新流程：每局先选顺序，再逐对结算。</summary>
    public enum BattlePhase
    {
        NotStarted = 0,
        OrderChoose = 1,
        OrdersRevealed = 2,
        PairResolved = 3,
        RoundEnd = 4,
        BattleEnded = 5
    }
}
