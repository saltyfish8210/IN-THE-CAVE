using System.Collections.Generic;
using System.Text;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 牌库查看文本。卡牌名来自 CardCatalog，新增卡牌不需要改这里。
    /// </summary>
    public static class DeckInspectionFormatter
    {
        public static string Format(DeckInspectionInfo info)
        {
            string enemyLabel = string.IsNullOrEmpty(info.EnemyName) ? "Enemy" : info.EnemyName;
            CardCatalog catalog = info.Cards ?? CardCatalog.Default;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("YOUR DECK (" + info.PlayerDeck.Count + ")");
            sb.AppendLine("  " + FormatComposition(info.PlayerDeck, catalog));
            sb.AppendLine();
            sb.AppendLine("ENEMY DECK (" + info.EnemyDeck.Count + ")");
            sb.AppendLine("  " + FormatComposition(info.EnemyDeck, catalog));
            sb.AppendLine();
            sb.AppendLine("PLAYED");
            sb.AppendLine("  You:   " + FormatSequence(info.PlayerPlayed, catalog));
            sb.AppendLine("  " + enemyLabel + ": " + FormatSequence(info.EnemyPlayed, catalog));
            sb.AppendLine();
            sb.AppendLine("DISCARDED (public)");
            sb.AppendLine("  You:   " + FormatSequence(info.PlayerDiscards, catalog));
            sb.AppendLine("  " + enemyLabel + ": " + FormatSequence(info.EnemyDiscards, catalog));
            sb.AppendLine();
            sb.AppendLine("HANDS");
            sb.AppendLine("  You:   " + info.PlayerHandCount + " cards, " + info.PlayerDrawCount + " left in deck");
            sb.AppendLine("  " + enemyLabel + ": " + info.EnemyHandCount + " cards, " + info.EnemyDrawCount + " left in deck");
            return sb.ToString();
        }

        public static string FormatComposition(IReadOnlyList<CardKind> cards, CardCatalog catalog = null)
        {
            if (cards == null || cards.Count == 0)
            {
                return "-";
            }

            Dictionary<CardKind, int> counts = new Dictionary<CardKind, int>();
            foreach (CardKind card in cards)
            {
                int count;
                counts.TryGetValue(card, out count);
                counts[card] = count + 1;
            }

            List<string> parts = new List<string>();
            CardCatalog source = catalog ?? CardCatalog.Default;
            foreach (CardDefinition definition in source.All)
            {
                int count;
                if (counts.TryGetValue(definition.Kind, out count))
                {
                    parts.Add(definition.DisplayName + " x" + count);
                    counts.Remove(definition.Kind);
                }
            }

            // 自定义目录中的未知牌种仍然显示出来，避免静默丢失。
            foreach (KeyValuePair<CardKind, int> pair in counts)
            {
                parts.Add(BattleText.KindName(pair.Key) + " x" + pair.Value);
            }

            return string.Join("   ", parts.ToArray());
        }

        public static string FormatSequence(IReadOnlyList<CardKind> cards, CardCatalog catalog = null)
        {
            if (cards == null || cards.Count == 0)
            {
                return "-";
            }

            List<string> names = new List<string>();
            foreach (CardKind card in cards)
            {
                names.Add(BattleText.KindName(card, catalog));
            }
            return string.Join(", ", names.ToArray());
        }
    }
}
