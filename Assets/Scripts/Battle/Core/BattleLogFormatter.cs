using InTheCave.Battle.Core;

/// <summary>把结构化事件转成玩家可读的日志。具体结算文案由引擎/UI 生成。</summary>
public static class BattleLogFormatter
{
    public static string Format(BattleEvent battleEvent)
    {
        if (battleEvent == null) return null;

        switch (battleEvent.Type)
        {
            case BattleEventType.RoundStarted:
                return "--- ROUND " + battleEvent.Round + " ---";
            case BattleEventType.HandsDealt:
            case BattleEventType.OrderLocked:
            case BattleEventType.OrdersRevealed:
            case BattleEventType.PairResolved:
            case BattleEventType.ResourceChanged:
            case BattleEventType.FaithDepleted:
                return battleEvent.Message;
            case BattleEventType.RoundEnded:
                return "Round " + battleEvent.Round + " complete.";
            case BattleEventType.BattleEnded:
                return "Battle ended: " + BattleText.OutcomeText(battleEvent.Outcome) + ".";
            default:
                return null;
        }
    }

    public static string KindName(CardKind? kind)
    {
        return BattleText.KindName(kind);
    }

    public static string KindName(CardKind kind)
    {
        return BattleText.KindName(kind);
    }

    public static string OutcomeText(BattleOutcome outcome)
    {
        return BattleText.OutcomeText(outcome);
    }
}
