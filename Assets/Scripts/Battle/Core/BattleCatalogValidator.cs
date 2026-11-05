using System;
using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 目录完整性校验：牌定义、规则实现、规则文案三者是否对得上。
    /// 启动时和编辑器工具都调用它，避免“代码里有规则、日志里没文案”这类漂移。
    /// </summary>
    public static class BattleCatalogValidator
    {
        public static IReadOnlyList<string> Validate(
            CardCatalog cards,
            CardEffectCatalog effects,
            BattleRuleCatalog rules)
        {
            List<string> issues = new List<string>();

            if (cards == null)
            {
                issues.Add("CardCatalog is null.");
                return issues;
            }
            if (effects == null)
            {
                issues.Add("CardEffectCatalog is null.");
                return issues;
            }
            if (rules == null)
            {
                issues.Add("BattleRuleCatalog is null.");
                return issues;
            }

            foreach (CardKind kind in Enum.GetValues(typeof(CardKind)))
            {
                CardDefinition definition;
                if (!cards.TryGet(kind, out definition))
                {
                    issues.Add("Missing card definition: " + kind + ".");
                }
            }

            ValidateRules(effects.SelfEffectRules, rules, issues);
            ValidateRules(effects.PlayEffectRules, rules, issues);
            ValidateRules(effects.MatchupRules, rules, issues);

            return issues;
        }

        private static void ValidateRules(
            IEnumerable<IBattleRule> ruleList,
            BattleRuleCatalog rules,
            List<string> issues)
        {
            foreach (IBattleRule rule in ruleList)
            {
                if (rule == null)
                {
                    issues.Add("Null rule in effect catalog.");
                    continue;
                }

                if (string.IsNullOrEmpty(rule.RuleId))
                {
                    issues.Add("Rule with empty RuleId: " + rule.GetType().Name + ".");
                    continue;
                }

                string description;
                if (!rules.TryGetDescription(rule.RuleId, out description))
                {
                    issues.Add("Missing rule description: " + rule.RuleId + ".");
                }
            }
        }
    }
}
