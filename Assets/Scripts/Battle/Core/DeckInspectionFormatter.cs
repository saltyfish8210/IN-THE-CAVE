using System.Collections.Generic;
using System.Text;

namespace InTheCave.Battle.Core
{
    /// <summary>牌库查看文本：牌组、双方公开手牌、本局未用牌、当前局 Pair 历史。</summary>
    public static class DeckInspectionFormatter
    {
        public static string Format(DeckInspectionInfo info)
        {
            string enemyLabel = string.IsNullOrEmpty(info.EnemyName) ? "Enemy" : info.EnemyName;
            CardCatalog catalog = info.Cards ?? CardCatalog.Default;
            BattleConfig config = info.Config ?? BattleConfig.Default;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("ROUND " + info.RoundNumber);
            sb.AppendLine();
            sb.AppendLine("YOUR DECK (" + info.PlayerDeck.Count + ")");
            sb.AppendLine("  " + FormatComposition(info.PlayerDeck, catalog));
            sb.AppendLine();
            sb.AppendLine("ENEMY DECK (" + info.EnemyDeck.Count + ")");
            sb.AppendLine("  " + FormatComposition(info.EnemyDeck, catalog));
            sb.AppendLine();
            sb.AppendLine("HANDS (public)");
            sb.AppendLine("  You:   " + FormatSequence(info.PlayerHand, catalog));
            sb.AppendLine("  " + enemyLabel + ": " + FormatSequence(info.EnemyHand, catalog));
            sb.AppendLine();
            sb.AppendLine("UNUSED THIS ROUND");
            sb.AppendLine("  You:   " + FormatSequence(info.PlayerUnused, catalog));
            sb.AppendLine("  " + enemyLabel + ": " + FormatSequence(info.EnemyUnused, catalog));
            sb.AppendLine();
            sb.AppendLine("PAIRS THIS ROUND");

            if (info.Pairs == null || info.Pairs.Count == 0)
            {
                sb.AppendLine("  -");
            }
            else
            {
                foreach (PairResolution pair in info.Pairs)
                {
                    sb.AppendLine("  " + PairResolutionFormatter.Format(
                        pair, catalog, config, enemyLabel));
                }
            }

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
