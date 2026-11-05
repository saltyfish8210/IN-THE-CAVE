using InTheCave.Battle.Core;

/// <summary>
/// 把结构化事件转成玩家可读的英文日志。
/// 卡牌名来自 BattleText，规则文案来自 BattleRuleCatalog；新增卡牌/规则不需要改这里。
/// </summary>
public static class BattleLogFormatter
{
    public static string Format(BattleEvent battleEvent)
    {
        switch (battleEvent.Type)
        {
            case BattleEventType.RuleApplied:
                return BattleRuleCatalog.Default.GetDescription(battleEvent.RuleId);
            case BattleEventType.ResourceChanged:
            case BattleEventType.FaithDepleted:
            case BattleEventType.FaithOverflowed:
            case BattleEventType.CardInteraction:
                return battleEvent.Message;
            case BattleEventType.RoundStarted:
                return "--- ROUND " + battleEvent.Round + " ---";
            case BattleEventType.RoundEndFaithLoss:
                return battleEvent.Message;
            case BattleEventType.RoundEnded:
                return "Round " + battleEvent.Round + " complete — reshuffling.";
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
