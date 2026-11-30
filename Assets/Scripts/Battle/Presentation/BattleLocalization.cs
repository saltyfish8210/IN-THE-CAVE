using System.Collections.Generic;
using System.Text;
using InTheCave.Battle.Core;

/// <summary>战斗界面的中文文案。Core 仍保留英文数据，表现层统一从这里取中文。</summary>
public static class BattleLocalization
{
    public const string TutorialTitle = "玩法说明";

    public static readonly string TutorialBody =
        "目标\n"
        + "把敌人的希望降到 0；你的希望归 0 则失败；双方同时归 0 则平局（剧情按失败处理）。\n"
        + "每对牌比较双方强度，强度高者获胜；强度相同则平局。\n"
        + "输掉一对，失败方信仰（FAITH）-2；平局则双方各信仰（FAITH）-1。\n"
        + "信仰归 0 时，失去 1 点希望并回满信仰。\n\n"
        + "每局\n"
        + "1. 双方公开 3 张手牌。\n"
        + "2. 点两张牌交换顺序。\n"
        + "3. 按“锁定顺序”，双方同时亮出顺序。\n"
        + "4. 3 对牌从左到右结算；点击继续下一对。\n\n"
        + "R：卡牌参考　L：战斗记录\n"
        + "点击“开始战斗”开始。";

    public static string CardName(CardKind kind)
    {
        switch (kind)
        {
            case CardKind.Person: return "凡人";
            case CardKind.Statue: return "佛像";
            case CardKind.Corpse: return "尸体";
            case CardKind.Fool: return "蠢货";
            case CardKind.Child: return "孩子";
            case CardKind.Cave: return "迷窟";
            case CardKind.HeadlessBuddha: return "佛首";
            case CardKind.Silence: return "安宁";
            case CardKind.GiantBuddha: return "巨佛";
            case CardKind.Resolute: return "坚定";
            default: return kind.ToString();
        }
    }

    public static string CardName(CardKind? kind)
    {
        return kind.HasValue ? CardName(kind.Value) : "?";
    }

    public static string StrengthText(CardDefinition definition)
    {
        string text;
        switch (definition.StrengthSource)
        {
            case CardStrengthSource.CurrentHope:
                text = "当前希望";
                break;
            case CardStrengthSource.CurrentFaith:
                text = "当前信仰";
                break;
            default:
                text = definition.ConstantStrength.ToString();
                break;
        }

        if (definition.StrengthBonus > 0)
        {
            text += "+" + definition.StrengthBonus;
        }
        return text;
    }

    public static string EffectText(CardDefinition definition)
    {
        int magnitude = definition.EffectMagnitude;
        int magnitude2 = definition.EffectMagnitude2;

        switch (definition.Effect)
        {
            case CardEffectKind.CorpseBeatsBuddhaClass:
                return "打出前自损" + magnitude + "信仰；对佛像类必胜；佛像类失败时改为失去"
                       + magnitude2 + "希望";
            case CardEffectKind.ChildLosesToCorpse:
                return "面对尸体时必败";
            case CardEffectKind.CaveSwapPairResult:
                return "交换本对胜负";
            case CardEffectKind.HeadlessBuddhaOpponentFaithLoss:
                return "对手失去" + magnitude + "信仰";
            case CardEffectKind.PeaceReduceBaseFaithLoss:
                return "本对双方基础信仰损失-" + magnitude + "（尸体自损仍生效）";
            case CardEffectKind.GiantBuddhaFaithBeforeStrength:
                return "强度前自己获得" + magnitude + "信仰";
            case CardEffectKind.Resolute:
                return "本场每打出过一次强度+" + magnitude
                       + "；失败或平局时信仰损失-" + magnitude2;
            default:
                return "无";
        }
    }

    public static string CardSummary(CardKind kind, CardCatalog cards)
    {
        CardDefinition definition = cards.Get(kind);
        string text = CardName(kind)
                      + " — 强度：" + StrengthText(definition)
                      + "；效果：" + EffectText(definition);

        if (definition.IsBuddhaClass)
        {
            text += "（佛像类）";
        }
        return text;
    }

    public static string EnemyName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "敌人";

        string lower = name.ToLowerInvariant();
        if (lower.Contains("stupid")) return "蠢货";
        if (lower.Contains("little")) return "小孩";
        if (lower.Contains("lost")) return "迷失者";
        if (lower.Contains("sorrowful")) return "悲伤者";
        if (lower.Contains("leader")) return "首领";
        return name;
    }

    public static string AiName(string name)
    {
        if (string.IsNullOrEmpty(name)) return "未知";
        if (name.IndexOf("DeepSeek", System.StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return "DeepSeek";
        }
        if (name.IndexOf("Local", System.StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return "本地 AI";
        }
        return name;
    }

    public static string RoundText(int round, int pair, int pairs)
    {
        return "第 " + round + " 局 · 第 " + pair + "/" + pairs + " 对";
    }

    public static string OutcomeText(BattleOutcome outcome)
    {
        switch (outcome)
        {
            case BattleOutcome.PlayerWin: return "你赢了";
            case BattleOutcome.EnemyWin: return "你输了";
            case BattleOutcome.Draw: return "平局（判定为失败）";
            default: return "战斗结束";
        }
    }

    public static string FormatPair(
        PairResolution resolution,
        CardCatalog cards,
        string enemyName,
        int roundNumber = 0)
    {
        CardCatalog catalog = cards ?? CardCatalog.Default;
        string enemy = string.IsNullOrEmpty(enemyName) ? "敌人" : enemyName;
        StringBuilder sb = new StringBuilder();

        if (roundNumber > 0)
        {
            sb.Append("第").Append(roundNumber).Append("局·");
        }
        sb.Append("第").Append(resolution.PairNumber).Append("对  ")
          .Append("你 ").Append(CardName(resolution.PlayerCard))
          .Append(" vs ").Append(enemy).Append(" ")
          .Append(CardName(resolution.EnemyCard))
          .Append("  强度 ").Append(resolution.PlayerStrength)
          .Append(":").Append(resolution.EnemyStrength);

        if (resolution.ForcedWinnerApplied) sb.Append("【效果压制】");
        if (resolution.ResultSwapped) sb.Append("【迷窟交换】");

        switch (resolution.Outcome)
        {
            case PairOutcome.PlayerWin:
                sb.Append("  你赢，").Append(enemy).Append("失去")
                  .Append(LossText(
                      resolution.EnemyFaithLoss,
                      resolution.EnemyHopeBefore,
                      resolution.EnemyHopeAfter))
                  .Append("。");
                break;
            case PairOutcome.EnemyWin:
                sb.Append("  ").Append(enemy).Append("赢，你失去")
                  .Append(LossText(
                      resolution.PlayerFaithLoss,
                      resolution.PlayerHopeBefore,
                      resolution.PlayerHopeAfter))
                  .Append("。");
                break;
            default:
                if (resolution.PlayerFaithLoss == resolution.EnemyFaithLoss)
                {
                    sb.Append("  平局，双方各失去")
                      .Append(resolution.PlayerFaithLoss).Append("信仰。");
                }
                else
                {
                    sb.Append("  平局，你失去")
                      .Append(resolution.PlayerFaithLoss).Append("信仰，")
                      .Append(enemy).Append("失去")
                      .Append(resolution.EnemyFaithLoss).Append("信仰。");
                }
                break;
        }

        sb.Append("  你 希望").Append(resolution.PlayerHopeAfter)
          .Append(" 信仰").Append(resolution.PlayerFaithAfter)
          .Append(" | ").Append(enemy)
          .Append(" 希望").Append(resolution.EnemyHopeAfter)
          .Append(" 信仰").Append(resolution.EnemyFaithAfter);

        return sb.ToString();
    }

    private static string LossText(int faithLoss, int hopeBefore, int hopeAfter)
    {
        int hopeLoss = hopeBefore - hopeAfter;
        if (faithLoss == 0 && hopeLoss > 0)
        {
            return hopeLoss + "希望";
        }
        return faithLoss + "信仰";
    }

    public static string ReferenceText(
        IReadOnlyList<CardKind> playerHand,
        IReadOnlyList<CardKind> enemyHand,
        CardCatalog cards)
    {
        CardCatalog catalog = cards ?? CardCatalog.Default;
        List<CardKind> unique = new List<CardKind>();
        AddUnique(unique, playerHand);
        AddUnique(unique, enemyHand);

        StringBuilder sb = new StringBuilder();
        sb.Append("卡牌强度与效果\n\n");
        foreach (CardKind kind in unique)
        {
            sb.Append("- ").Append(CardSummary(kind, catalog)).Append('\n');
        }
        return sb.ToString().TrimEnd('\n');
    }

    private static void AddUnique(List<CardKind> target, IReadOnlyList<CardKind> source)
    {
        if (source == null) return;
        foreach (CardKind kind in source)
        {
            if (!target.Contains(kind)) target.Add(kind);
        }
    }

    public static string FormatDeck(DeckInspectionInfo info)
    {
        if (info == null) return string.Empty;

        CardCatalog catalog = info.Cards ?? CardCatalog.Default;
        string enemy = EnemyName(info.EnemyName);
        StringBuilder sb = new StringBuilder();
        sb.Append("第 ").Append(info.RoundNumber).Append(" 局\n\n");
        sb.Append("你的牌组（").Append(Count(info.PlayerDeck)).Append("）\n  ")
          .Append(Composition(info.PlayerDeck, catalog)).Append("\n\n");
        sb.Append("敌人牌组（").Append(Count(info.EnemyDeck)).Append("）\n  ")
          .Append(Composition(info.EnemyDeck, catalog)).Append("\n\n");
        sb.Append("手牌（公开）\n  你：").Append(Sequence(info.PlayerHand)).Append('\n')
          .Append("  ").Append(enemy).Append("：").Append(Sequence(info.EnemyHand)).Append("\n\n");
        sb.Append("本局未用\n  你：").Append(Sequence(info.PlayerUnused)).Append('\n')
          .Append("  ").Append(enemy).Append("：").Append(Sequence(info.EnemyUnused)).Append("\n\n");
        sb.Append("本局对局\n");

        if (info.Pairs == null || info.Pairs.Count == 0)
        {
            sb.Append("  -");
        }
        else
        {
            foreach (PairResolution pair in info.Pairs)
            {
                sb.Append("  ").Append(FormatPair(pair, catalog, enemy)).Append('\n');
            }
        }

        return sb.ToString();
    }

    private static int Count(IReadOnlyList<CardKind> cards)
    {
        return cards != null ? cards.Count : 0;
    }

    private static string Composition(IReadOnlyList<CardKind> cards, CardCatalog catalog)
    {
        if (cards == null || cards.Count == 0) return "-";

        Dictionary<CardKind, int> counts = new Dictionary<CardKind, int>();
        foreach (CardKind kind in cards)
        {
            int count;
            counts.TryGetValue(kind, out count);
            counts[kind] = count + 1;
        }

        List<string> parts = new List<string>();
        foreach (CardDefinition definition in catalog.All)
        {
            int count;
            if (counts.TryGetValue(definition.Kind, out count))
            {
                parts.Add(CardName(definition.Kind) + "×" + count);
                counts.Remove(definition.Kind);
            }
        }

        foreach (KeyValuePair<CardKind, int> pair in counts)
        {
            parts.Add(CardName(pair.Key) + "×" + pair.Value);
        }
        return string.Join("  ", parts.ToArray());
    }

    private static string Sequence(IReadOnlyList<CardKind> cards)
    {
        if (cards == null || cards.Count == 0) return "-";

        List<string> names = new List<string>();
        foreach (CardKind kind in cards)
        {
            names.Add(CardName(kind));
        }
        return string.Join("、", names.ToArray());
    }
}
