using System.Linq;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class CardDefinitionTests
    {
        [Test]
        public void DefaultCatalog_RegistersAllKinds()
        {
            var kinds = CardCatalog.Default.All.Select(d => d.Kind).OrderBy(k => (int)k).ToArray();
            var expected = Enumerable.Range(0, 10).Select(i => (CardKind)i).ToArray();
            CollectionAssert.AreEqual(expected, kinds);
        }

        [Test]
        public void StrengthSources_MatchTheRedesign()
        {
            Assert.AreEqual(CardStrengthSource.CurrentHope,
                CardCatalog.Default.Get(CardKind.Person).StrengthSource);
            Assert.AreEqual(CardStrengthSource.CurrentFaith,
                CardCatalog.Default.Get(CardKind.Statue).StrengthSource);
            Assert.AreEqual(CardStrengthSource.CurrentHope,
                CardCatalog.Default.Get(CardKind.Child).StrengthSource);
            Assert.AreEqual(1, CardCatalog.Default.Get(CardKind.Child).StrengthBonus);
            Assert.AreEqual(CardStrengthSource.CurrentHope,
                CardCatalog.Default.Get(CardKind.Cave).StrengthSource);
            Assert.AreEqual(0, CardCatalog.Default.Get(CardKind.Cave).StrengthBonus);
            Assert.AreEqual(CardStrengthSource.CurrentFaith,
                CardCatalog.Default.Get(CardKind.HeadlessBuddha).StrengthSource);
            Assert.AreEqual(0, CardCatalog.Default.Get(CardKind.HeadlessBuddha).ConstantStrength);
            Assert.AreEqual(1, CardCatalog.Default.Get(CardKind.Corpse).ConstantStrength);
            Assert.AreEqual(3, CardCatalog.Default.Get(CardKind.Fool).ConstantStrength);
            Assert.AreEqual(1, CardCatalog.Default.Get(CardKind.Silence).ConstantStrength);
            Assert.AreEqual(CardStrengthSource.CurrentFaith,
                CardCatalog.Default.Get(CardKind.GiantBuddha).StrengthSource);
            Assert.AreEqual(2, CardCatalog.Default.Get(CardKind.Resolute).ConstantStrength);
        }

        [Test]
        public void EffectMagnitudes_MatchCurrentRules()
        {
            Assert.AreEqual(1, CardCatalog.Default.Get(CardKind.Corpse).EffectMagnitude);
            Assert.AreEqual(1, CardCatalog.Default.Get(CardKind.Corpse).EffectMagnitude2);
            Assert.AreEqual(1, CardCatalog.Default.Get(CardKind.HeadlessBuddha).EffectMagnitude);
            Assert.AreEqual(1, CardCatalog.Default.Get(CardKind.Silence).EffectMagnitude);
            Assert.AreEqual(2, CardCatalog.Default.Get(CardKind.GiantBuddha).EffectMagnitude);
            Assert.AreEqual(1, CardCatalog.Default.Get(CardKind.Resolute).EffectMagnitude);
            Assert.AreEqual(1, CardCatalog.Default.Get(CardKind.Resolute).EffectMagnitude2);
        }

        [Test]
        public void CardStrengthPreview_IncludesDynamicEffects()
        {
            Assert.AreEqual(3, CardStrengthPreview.Evaluate(
                CardCatalog.Default.Get(CardKind.Person), 3, 5, 5, 0));
            Assert.AreEqual(4, CardStrengthPreview.Evaluate(
                CardCatalog.Default.Get(CardKind.Child), 3, 5, 5, 0));
            Assert.AreEqual(2, CardStrengthPreview.Evaluate(
                CardCatalog.Default.Get(CardKind.Statue), 5, 2, 5, 0));
            Assert.AreEqual(5, CardStrengthPreview.Evaluate(
                CardCatalog.Default.Get(CardKind.GiantBuddha), 5, 4, 5, 0));
            Assert.AreEqual(5, CardStrengthPreview.Evaluate(
                CardCatalog.Default.Get(CardKind.GiantBuddha), 5, 5, 5, 0));
            Assert.AreEqual(2, CardStrengthPreview.Evaluate(
                CardCatalog.Default.Get(CardKind.Resolute), 5, 5, 5, 0));
            Assert.AreEqual(4, CardStrengthPreview.Evaluate(
                CardCatalog.Default.Get(CardKind.Resolute), 5, 5, 5, 2));
            Assert.AreEqual(1, CardStrengthPreview.Evaluate(
                CardCatalog.Default.Get(CardKind.Corpse), 5, 5, 5, 0));

            StringAssert.Contains("current FAITH + 2", CardStrengthPreview.Describe(
                CardCatalog.Default.Get(CardKind.GiantBuddha)));
            StringAssert.Contains("2 + 1 per previous play", CardStrengthPreview.Describe(
                CardCatalog.Default.Get(CardKind.Resolute)));
        }

        [Test]
        public void Child_StrengthIsHopePlusOne_AndLosesToCorpse()
        {
            CardDefinition child = CardCatalog.Default.Get(CardKind.Child);

            Assert.AreEqual("current HOPE + 1", child.StrengthDescription);
            Assert.AreEqual(CardEffectKind.ChildLosesToCorpse, child.Effect);
        }

        [Test]
        public void Headless_StrengthUsesFaith_AndPunishesOpponentFaith()
        {
            CardDefinition head = CardCatalog.Default.Get(CardKind.HeadlessBuddha);

            Assert.AreEqual("current FAITH", head.StrengthDescription);
            Assert.AreEqual(CardEffectKind.HeadlessBuddhaOpponentFaithLoss, head.Effect);
            Assert.IsTrue(head.IsBuddhaClass);
            Assert.IsFalse(head.IsPlaceholder);
        }

        [Test]
        public void Cave_SwapsPairResult_AndIsBuddhaClass()
        {
            CardDefinition cave = CardCatalog.Default.Get(CardKind.Cave);

            Assert.AreEqual("CAVE", cave.DisplayName);
            Assert.AreEqual("current HOPE", cave.StrengthDescription);
            Assert.AreEqual(CardEffectKind.CaveSwapPairResult, cave.Effect);
            Assert.IsTrue(cave.IsBuddhaClass);
            Assert.IsFalse(cave.IsPlaceholder);
        }

        [Test]
        public void PeaceGiantResolute_HaveExpectedRules()
        {
            CardDefinition peace = CardCatalog.Default.Get(CardKind.Silence);
            Assert.AreEqual(1, peace.ConstantStrength);
            Assert.AreEqual(CardEffectKind.PeaceReduceBaseFaithLoss, peace.Effect);

            CardDefinition giant = CardCatalog.Default.Get(CardKind.GiantBuddha);
            Assert.AreEqual(CardStrengthSource.CurrentFaith, giant.StrengthSource);
            Assert.AreEqual(CardEffectKind.GiantBuddhaFaithBeforeStrength, giant.Effect);
            Assert.IsTrue(giant.IsBuddhaClass);

            CardDefinition resolute = CardCatalog.Default.Get(CardKind.Resolute);
            Assert.AreEqual(2, resolute.ConstantStrength);
            Assert.AreEqual(CardEffectKind.Resolute, resolute.Effect);
            Assert.IsFalse(resolute.IsPlaceholder);
        }

        [Test]
        public void BuddhaClass_ContainsStatueHeadlessAndGiant()
        {
            Assert.IsTrue(CardCatalog.Default.Get(CardKind.Statue).IsBuddhaClass);
            Assert.IsTrue(CardCatalog.Default.Get(CardKind.HeadlessBuddha).IsBuddhaClass);
            Assert.IsTrue(CardCatalog.Default.Get(CardKind.GiantBuddha).IsBuddhaClass);
            Assert.IsTrue(CardCatalog.Default.Get(CardKind.Cave).IsBuddhaClass);
            Assert.IsFalse(CardCatalog.Default.Get(CardKind.Person).IsBuddhaClass);
            Assert.IsFalse(CardCatalog.Default.Get(CardKind.Corpse).IsBuddhaClass);
        }

        [Test]
        public void DefinedCards_AreNotPlaceholders()
        {
            foreach (CardKind kind in System.Enum.GetValues(typeof(CardKind)))
            {
                Assert.IsFalse(CardCatalog.Default.Get(kind).IsPlaceholder, kind + " should not be a placeholder.");
            }
        }

        [Test]
        public void DefaultCatalog_PassesValidator()
        {
            Assert.IsEmpty(BattleCatalogValidator.Validate(
                CardCatalog.Default, CardEffectRegistry.Default));
        }

        [Test]
        public void CardReferenceFormatter_ListsCurrentHandsAndTags()
        {
            string text = CardReferenceFormatter.Format(
                new[] { CardKind.Person, CardKind.Corpse },
                new[] { CardKind.Statue, CardKind.HeadlessBuddha },
                CardCatalog.Default);

            StringAssert.Contains("MORTAL", text);
            StringAssert.Contains("CORPSE", text);
            StringAssert.Contains("BUDDHA-CLASS", text);
            StringAssert.DoesNotContain("[UNDEFINED]", text);
            StringAssert.Contains("EFFECT:", text);
        }
    }
}
