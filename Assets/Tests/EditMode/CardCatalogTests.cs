using System;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    /// <summary>防止新增 CardKind 后漏注册：目录/文案必须覆盖所有牌型与规则。</summary>
    public class CardCatalogTests
    {
        [Test]
        public void CardCatalog_RegistersEveryCardKind()
        {
            foreach (CardKind kind in Enum.GetValues(typeof(CardKind)))
            {
                CardDefinition definition;
                Assert.IsTrue(
                    CardCatalog.Default.TryGet(kind, out definition),
                    "Missing CardCatalog entry for " + kind);
                Assert.IsFalse(
                    string.IsNullOrEmpty(definition.DisplayName),
                    "Missing DisplayName for " + kind);
            }
        }

        [Test]
        public void BattleRuleCatalog_DescribesEveryEffectRuleId()
        {
            string description;

            foreach (ICardSelfEffectRule rule in CardEffectCatalog.Default.SelfEffectRules)
            {
                Assert.IsTrue(
                    BattleRuleCatalog.Default.TryGetDescription(rule.RuleId, out description),
                    "Missing BattleRuleCatalog description for " + rule.RuleId);
            }

            foreach (ICardPlayEffectRule rule in CardEffectCatalog.Default.PlayEffectRules)
            {
                Assert.IsTrue(
                    BattleRuleCatalog.Default.TryGetDescription(rule.RuleId, out description),
                    "Missing BattleRuleCatalog description for " + rule.RuleId);
            }

            foreach (IMatchupRule rule in CardEffectCatalog.Default.MatchupRules)
            {
                Assert.IsTrue(
                    BattleRuleCatalog.Default.TryGetDescription(rule.RuleId, out description),
                    "Missing BattleRuleCatalog description for " + rule.RuleId);
            }
        }
    }
}
