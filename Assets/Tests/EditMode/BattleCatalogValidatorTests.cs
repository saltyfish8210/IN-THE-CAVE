using System.Collections.Generic;
using System.Linq;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleCatalogValidatorTests
    {
        [Test]
        public void DefaultCatalogs_HaveNoIssues()
        {
            IReadOnlyList<string> issues = BattleCatalogValidator.Validate(
                CardCatalog.Default,
                CardEffectCatalog.Default,
                BattleRuleCatalog.Default);

            Assert.IsEmpty(issues);
        }

        [Test]
        public void MissingCardDefinition_IsReported()
        {
            List<CardDefinition> definitions = CardCatalog.Default.All
                .Where(definition => definition.Kind != CardKind.Person)
                .ToList();
            CardCatalog cards = new CardCatalog(definitions);

            IReadOnlyList<string> issues = BattleCatalogValidator.Validate(
                cards,
                CardEffectCatalog.Default,
                BattleRuleCatalog.Default);

            Assert.IsTrue(issues.Contains("Missing card definition: Person."));
        }

        [Test]
        public void MissingRuleDescription_IsReported()
        {
            BattleRuleCatalog emptyRules = new BattleRuleCatalog(
                new Dictionary<string, string>());

            IReadOnlyList<string> issues = BattleCatalogValidator.Validate(
                CardCatalog.Default,
                CardEffectCatalog.Default,
                emptyRules);

            Assert.IsTrue(issues.Any(issue => issue.StartsWith("Missing rule description:")));
        }

        [Test]
        public void NullCatalog_IsReported()
        {
            IReadOnlyList<string> issues = BattleCatalogValidator.Validate(
                null,
                CardEffectCatalog.Default,
                BattleRuleCatalog.Default);

            Assert.AreEqual(1, issues.Count);
            StringAssert.Contains("CardCatalog is null", issues[0]);
        }
    }
}
