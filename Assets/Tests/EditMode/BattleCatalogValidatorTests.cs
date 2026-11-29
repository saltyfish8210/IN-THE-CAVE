using System.Collections.Generic;
using System.Linq;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleCatalogValidatorTests
    {
        [Test]
        public void DefaultCatalogAndRegistry_AreValid()
        {
            Assert.IsEmpty(BattleCatalogValidator.Validate(
                CardCatalog.Default, CardEffectRegistry.Default));
        }

        [Test]
        public void MissingCardKind_IsReported()
        {
            List<CardDefinition> definitions = CardDefinitionDefaults.CreateAll()
                .Where(d => d.Kind != CardKind.Cave)
                .ToList();
            CardCatalog catalog = new CardCatalog(definitions);

            IReadOnlyList<string> issues = BattleCatalogValidator.Validate(
                catalog, CardEffectRegistry.Default);

            StringAssert.Contains("Cave", string.Join(" ", issues));
        }

        [Test]
        public void UnregisteredEffect_IsReported()
        {
            List<CardDefinition> definitions = CardDefinitionDefaults.CreateAll()
                .Select(d => d.Kind == CardKind.Person
                    ? new CardDefinition(
                        CardKind.Person, "MORTAL",
                        CardStrengthSource.CurrentHope, 0,
                        (CardEffectKind)99, 0,
                        false, false, "invalid")
                    : d)
                .ToList();

            IReadOnlyList<string> issues = BattleCatalogValidator.Validate(
                new CardCatalog(definitions), CardEffectRegistry.Default);

            StringAssert.Contains("unregistered effect", string.Join(" ", issues));
        }

        [Test]
        public void MissingEffectMagnitude_IsReported()
        {
            List<CardDefinition> definitions = CardDefinitionDefaults.CreateAll()
                .Select(d => d.Kind == CardKind.GiantBuddha
                    ? new CardDefinition(
                        CardKind.GiantBuddha, "GIANT BUDDHA",
                        CardStrengthSource.CurrentFaith, 0,
                        CardEffectKind.GiantBuddhaFaithBeforeStrength, 0,
                        true, false, "owner gains FAITH")
                    : d)
                .ToList();

            IReadOnlyList<string> issues = BattleCatalogValidator.Validate(
                new CardCatalog(definitions), CardEffectRegistry.Default);

            StringAssert.Contains("effectMagnitude", string.Join(" ", issues));
        }

        [Test]
        public void NullInputs_AreReported()
        {
            Assert.IsNotEmpty(BattleCatalogValidator.Validate(null, CardEffectRegistry.Default));
            Assert.IsNotEmpty(BattleCatalogValidator.Validate(CardCatalog.Default, null));
        }
    }
}
