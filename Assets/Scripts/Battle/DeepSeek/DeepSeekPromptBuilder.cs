using System.Collections.Generic;
using System.Text;
using InTheCave.Battle.Core;

namespace InTheCave.Battle.DeepSeek
{
    /// <summary>
    /// 纯 C# 的 prompt 构造。规则和卡牌描述来自 Core 的 CardCatalog；
    /// 双方手牌公开，顺序永远隐藏。
    /// </summary>
    public static class DeepSeekPromptBuilder
    {
        public static string BuildSystemPrompt(
            CardCatalog cards,
            BattleConfig config,
            BattleEnemyAiProfile profile = null)
        {
            CardCatalog catalog = cards ?? CardCatalog.Default;
            BattleConfig battle = config ?? BattleConfig.Default;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("You are the enemy AI in a card duel game. Reply with JSON only.");
            if (profile != null && !string.IsNullOrEmpty(profile.PersonalityPrompt))
            {
                sb.AppendLine("Your personality/strategy: " + profile.PersonalityPrompt);
            }
            sb.AppendLine("HOPE and FAITH start at " + battle.StartingHope + "/" + battle.StartingFaith
                          + " and cap at " + battle.MaxHope + "/" + battle.MaxFaith + ".");
            sb.AppendLine("Each round: each side shuffles its " + battle.DeckSize
                          + "-card deck, draws " + battle.HandSize
                          + " cards, and BOTH hands are revealed to the opponent.");
            sb.AppendLine("Each side then secretly chooses a permutation (order) of its hand indices. Both orders are revealed after both lock; order cannot change.");
            sb.AppendLine("The three pairs resolve sequentially in the locked order. HOPE/FAITH change after each pair, so a card's strength can change between pairs.");
            sb.AppendLine("All card effects trigger before strength is calculated. Effects that depend on the pair result are registered before strength and applied after the result.");
            sb.AppendLine("Pair result: higher strength wins; equal strength is a tie. The loser loses "
                          + battle.PairLoserFaithLoss + " FAITH; on a tie both sides lose "
                          + battle.PairTieFaithLoss + " FAITH; the winner loses nothing.");
            sb.AppendLine("If FAITH would drop to 0 or below: lose 1 HOPE and refill FAITH to "
                          + battle.MaxFaith + ". If HOPE reaches 0, that side loses immediately; if both reach 0 at the same check, the battle is a draw.");
            sb.AppendLine("FAITH increases are capped at 5; there is no overflow and no end-of-round FAITH loss.");
            sb.AppendLine("Cards:");
            foreach (CardDefinition definition in catalog.All)
            {
                sb.AppendLine("- " + DescribeCard(definition));
            }
            sb.AppendLine("Return JSON only: {\"order\": [a, b, c]} where the array is a permutation of your hand indices (each index exactly once).");
            return sb.ToString();
        }

        public static string BuildUserPrompt(
            BattleOrderContext context,
            CardCatalog cards = null)
        {
            CardCatalog catalog = cards ?? CardCatalog.Default;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Round " + context.RoundNumber + ".");
            sb.AppendLine("You are the " + (context.Side == BattleSide.Player ? "PLAYER" : "ENEMY") + ".");
            sb.AppendLine("Your HOPE " + context.OwnHope + "/" + context.MaxHope
                          + ", FAITH " + context.OwnFaith + "/" + context.MaxFaith
                          + "; opponent HOPE " + context.OpponentHope + "/" + context.MaxHope
                          + ", FAITH " + context.OpponentFaith + "/" + context.MaxFaith + ".");
            sb.AppendLine("Your hand (public): " + DescribeHand(context.OwnHand, catalog));
            sb.AppendLine("Opponent hand (public): " + DescribeHand(context.OpponentHand, catalog));
            sb.AppendLine("Your deck composition: " + Join(context.OwnDeck, catalog));
            sb.AppendLine("Opponent deck composition: " + Join(context.OpponentDeck, catalog));
            sb.AppendLine("Your RESOLUTE plays this battle: " + context.OwnResolutePlays
                          + "; opponent: " + context.OpponentResolutePlays + ".");
            sb.AppendLine("Choose an order for your hand. Legal hand indices are 0 to "
                          + (context.OwnHand.Count - 1) + "; each index must appear exactly once.");
            sb.AppendLine("Return JSON only: {\"order\": [...]}");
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

        private static string DescribeHand(IReadOnlyList<CardKind> cards, CardCatalog catalog)
        {
            if (cards == null || cards.Count == 0) return "-";

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < cards.Count; i++)
            {
                if (i > 0) sb.Append("; ");
                sb.Append(i).Append(" = ").Append(BattleText.KindName(cards[i], catalog));
            }
            return sb.ToString();
        }

        private static string DescribeCard(CardDefinition definition)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(definition.DisplayName)
              .Append(" — STR: ").Append(definition.StrengthDescription)
              .Append("; EFFECT: ")
              .Append(string.IsNullOrEmpty(definition.EffectDescription)
                  ? "none"
                  : definition.EffectDescription);
            if (definition.IsBuddhaClass) sb.Append(" [BUDDHA-CLASS]");
            if (definition.IsPlaceholder) sb.Append(" [EFFECT TBD]");
            return sb.ToString();
        }
    }
}
