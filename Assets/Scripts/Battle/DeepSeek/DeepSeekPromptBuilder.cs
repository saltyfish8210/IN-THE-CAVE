using System.Collections.Generic;
using System.Text;
using InTheCave.Battle.Core;

namespace InTheCave.Battle.DeepSeek
{
    /// <summary>
    /// 纯 C# 的 prompt 构造。规则段从 BattleRuleCatalog/CardCatalog 生成，
    /// 新增卡牌或规则会自动进入 prompt。
    /// </summary>
    public static class DeepSeekPromptBuilder
    {
        public static string BuildSystemPrompt(CardCatalog cards, BattleRuleCatalog rules)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("You are the enemy AI in a card duel game. Reply with JSON only.");
            sb.AppendLine("Resources: HOPE starts at 2 (max 3), FAITH starts at 3 (max 3).");
            sb.AppendLine("The battle ends when a side has both HOPE 0 and FAITH 0.");
            sb.AppendLine("If FAITH would drop to 0 or below: if HOPE > 0, lose 1 HOPE and reset FAITH to 3; if HOPE is 0, HOPE and FAITH both become 0.");
            sb.AppendLine("If FAITH would exceed 3: gain 1 HOPE, then FAITH restarts from 0 with any points beyond the first overflow point (e.g. FAITH 3 + 1 -> HOPE +1, FAITH 0; FAITH 3 + 2 -> HOPE +1, FAITH 1).");
            sb.AppendLine("At the end of every round, both sides lose 1 FAITH (before the next deal).");
            sb.AppendLine("Cards: " + JoinCardNames(cards) + ".");
            sb.AppendLine("Rules:");
            foreach (KeyValuePair<string, string> entry in rules.All)
            {
                sb.AppendLine("- " + entry.Value);
            }
            sb.AppendLine("- All other pairs do nothing.");
            sb.AppendLine("Resolution order: single-card effects resolve first, then the pair rule. Cards are never replaced or redrawn.");
            sb.AppendLine("Each turn: choose a hand index; both sides play simultaneously.");
            return sb.ToString();
        }

        public static string BuildUserPrompt(
            BattleDecisionContext context,
            bool includeHiddenInformation,
            CardCatalog cards = null)
        {
            CardCatalog catalog = cards ?? CardCatalog.Default;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Phase: CARD");
            sb.AppendLine("Round " + context.RoundNumber + " / Turn " + context.TurnNumber
                          + " of " + context.TurnsPerRound);
            sb.AppendLine("You are the " + (context.Side == BattleSide.Player ? "PLAYER" : "ENEMY") + ".");
            sb.AppendLine("Your HOPE " + context.OwnHope + ", FAITH " + context.OwnFaith
                          + "; opponent HOPE " + context.OpponentHope + ", FAITH " + context.OpponentFaith + ".");
            sb.AppendLine("Your hand: " + Join(context.OwnHand, catalog));
            sb.AppendLine("Your deck composition: " + Join(context.OwnDeck, catalog));
            sb.AppendLine("Your played cards: " + Join(context.OwnPlayed, catalog));
            sb.AppendLine("Your public discards: " + Join(context.OwnDiscards, catalog));
            sb.AppendLine("Opponent deck composition: " + Join(context.OpponentDeck, catalog));
            sb.AppendLine("Opponent played cards: " + Join(context.OpponentPlayed, catalog));
            sb.AppendLine("Opponent public discards: " + Join(context.OpponentDiscards, catalog));
            sb.AppendLine("Opponent hand count: " + context.OpponentHandCount
                          + "; your draw pile count: " + context.OwnDrawPileCount);

            if (includeHiddenInformation)
            {
                sb.AppendLine("HIDDEN opponent hand: " + Join(context.OpponentHand, catalog));
                sb.AppendLine("HIDDEN your draw pile: " + Join(context.OwnDrawPile, catalog));
                sb.AppendLine("HIDDEN opponent draw pile: " + Join(context.OpponentDrawPile, catalog));
            }

            sb.AppendLine("Legal card indices:");
            for (int i = 0; i < context.OwnHand.Count; i++)
            {
                sb.AppendLine("  " + i + " = " + BattleText.KindName(context.OwnHand[i], catalog));
            }
            sb.AppendLine("Return JSON only: {\"card_index\": <int>}");

            return sb.ToString();
        }

        public static string Join(IReadOnlyList<CardKind> cards, CardCatalog catalog = null)
        {
            if (cards == null || cards.Count == 0) return "-";

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < cards.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(BattleText.KindName(cards[i], catalog));
            }
            return sb.ToString();
        }

        private static string JoinCardNames(CardCatalog cards)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < cards.All.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(cards.All[i].DisplayName);
            }
            return sb.ToString();
        }
    }
}
