using System.Collections.Generic;
using System.Text;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 生成本场战斗中可能出现的卡牌交互（组合/出牌特效）说明。
    /// 只枚举双方牌库实际存在的牌，并按规则 catalog 去重。
    /// </summary>
    public static class BattleInteractionFormatter
    {
        public static IReadOnlyList<string> Format(
            IReadOnlyList<CardKind> playerDeck,
            IReadOnlyList<CardKind> enemyDeck,
            CardEffectCatalog effects = null,
            BattleRuleCatalog rules = null)
        {
            CardEffectCatalog effectCatalog = effects ?? CardEffectCatalog.Default;
            BattleRuleCatalog ruleCatalog = rules ?? BattleRuleCatalog.Default;

            List<CardKind> playerKinds = DistinctKinds(playerDeck);
            List<CardKind> enemyKinds = DistinctKinds(enemyDeck);

            List<string> lines = new List<string>();
            HashSet<string> seen = new HashSet<string>();

            foreach (IMatchupRule rule in effectCatalog.MatchupRules)
            {
                foreach (CardKind playerCard in playerKinds)
                {
                    foreach (CardKind enemyCard in enemyKinds)
                    {
                        if (rule.Matches(playerCard, enemyCard))
                        {
                            AddRule(rule.RuleId, ruleCatalog, seen, lines);
                        }
                    }
                }
            }

            foreach (ICardPlayEffectRule rule in effectCatalog.PlayEffectRules)
            {
                foreach (CardKind playerCard in playerKinds)
                {
                    foreach (CardKind enemyCard in enemyKinds)
                    {
                        if (rule.Matches(playerCard) && rule.CanTrigger(playerCard, enemyCard)
                            || rule.Matches(enemyCard) && rule.CanTrigger(enemyCard, playerCard))
                        {
                            AddRule(rule.RuleId, ruleCatalog, seen, lines);
                        }
                    }
                }
            }

            return lines;
        }

        public static string FormatText(
            IReadOnlyList<CardKind> playerDeck,
            IReadOnlyList<CardKind> enemyDeck,
            CardEffectCatalog effects = null,
            BattleRuleCatalog rules = null)
        {
            IReadOnlyList<string> lines = Format(playerDeck, enemyDeck, effects, rules);
            if (lines.Count == 0)
            {
                return "No card interactions in this battle.";
            }

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < lines.Count; i++)
            {
                if (i > 0) sb.AppendLine();
                sb.Append("- ").Append(lines[i]);
            }
            return sb.ToString();
        }

        private static void AddRule(
            string ruleId,
            BattleRuleCatalog rules,
            HashSet<string> seen,
            List<string> lines)
        {
            if (!seen.Add(ruleId)) return;
            lines.Add(rules.GetDescription(ruleId));
        }

        private static List<CardKind> DistinctKinds(IReadOnlyList<CardKind> cards)
        {
            List<CardKind> kinds = new List<CardKind>();
            if (cards == null) return kinds;

            HashSet<CardKind> seen = new HashSet<CardKind>();
            foreach (CardKind card in cards)
            {
                if (seen.Add(card)) kinds.Add(card);
            }
            return kinds;
        }
    }
}
