using System.Collections.Generic;
using System.Text;

namespace InTheCave.Battle.Core
{
    /// <summary>左侧面板：显示双方当前手牌涉及到的卡牌强度/效果。</summary>
    public static class CardReferenceFormatter
    {
        public static string Format(
            IReadOnlyList<CardKind> playerHand,
            IReadOnlyList<CardKind> enemyHand,
            CardCatalog cards)
        {
            CardCatalog catalog = cards ?? CardCatalog.Default;

            Dictionary<CardKind, int> counts = new Dictionary<CardKind, int>();
            AddCounts(counts, playerHand);
            AddCounts(counts, enemyHand);

            if (counts.Count == 0)
            {
                return "No cards in hand.";
            }

            StringBuilder sb = new StringBuilder();
            bool first = true;
            foreach (CardDefinition definition in catalog.All)
            {
                int count;
                if (!counts.TryGetValue(definition.Kind, out count))
                {
                    continue;
                }

                if (!first) sb.AppendLine();
                first = false;

                sb.Append("- ").Append(definition.DisplayName);
                if (count > 1) sb.Append(" x").Append(count);
                sb.Append(" — STR: ").Append(definition.StrengthDescription);
                sb.Append(". EFFECT: ");
                sb.Append(string.IsNullOrEmpty(definition.EffectDescription)
                    ? "none"
                    : definition.EffectDescription);
                sb.Append('.');
                if (definition.IsBuddhaClass) sb.Append(" [BUDDHA-CLASS]");
                if (definition.IsPlaceholder) sb.Append(" [UNDEFINED]");
            }

            return sb.ToString();
        }

        private static void AddCounts(Dictionary<CardKind, int> counts, IReadOnlyList<CardKind> cards)
        {
            if (cards == null) return;
            for (int i = 0; i < cards.Count; i++)
            {
                CardKind kind = cards[i];
                int count;
                counts.TryGetValue(kind, out count);
                counts[kind] = count + 1;
            }
        }
    }
}
