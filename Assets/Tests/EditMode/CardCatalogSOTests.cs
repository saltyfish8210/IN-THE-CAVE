using System.Collections.Generic;
using InTheCave.Battle.Content;
using InTheCave.Battle.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace InTheCave.Battle.Tests
{
    public class CardCatalogSOTests
    {
        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object obj in _created)
            {
                if (obj != null) Object.DestroyImmediate(obj);
            }
            _created.Clear();
        }

        [Test]
        public void ToDefinition_UnconfiguredUsesDefaults()
        {
            CardDefinitionSO card = CreateCard(CardKind.Corpse);
            card.displayName = "CUSTOM";
            card.behaviorConfigured = false;

            CardDefinition definition = card.ToDefinition();

            Assert.AreEqual("CORPSE", definition.DisplayName);
            Assert.AreEqual(CardStrengthSource.Constant, definition.StrengthSource);
            Assert.AreEqual(1, definition.ConstantStrength);
            Assert.AreEqual(CardEffectKind.CorpseBeatsBuddhaClass, definition.Effect);
        }

        [Test]
        public void ToDefinition_ConfiguredUsesSerializedFields()
        {
            CardDefinitionSO card = CreateCard(CardKind.Person);
            card.displayName = "CUSTOM";
            card.behaviorConfigured = true;
            card.strengthSource = CardStrengthSource.Constant;
            card.constantStrength = 4;
            card.strengthBonus = 2;
            card.effectKind = CardEffectKind.None;
            card.effectMagnitude = 0;
            card.effectMagnitude2 = 1;
            card.isBuddhaClass = true;
            card.isPlaceholder = false;
            card.effectDescription = "custom effect";

            CardDefinition definition = card.ToDefinition();

            Assert.AreEqual("CUSTOM", definition.DisplayName);
            Assert.AreEqual(CardStrengthSource.Constant, definition.StrengthSource);
            Assert.AreEqual(4, definition.ConstantStrength);
            Assert.AreEqual(2, definition.StrengthBonus);
            Assert.AreEqual("6", definition.StrengthDescription);
            Assert.IsTrue(definition.IsBuddhaClass);
            Assert.AreEqual(1, definition.EffectMagnitude2);
            Assert.AreEqual("custom effect", definition.EffectDescription);
        }

        [Test]
        public void Build_AddsMissingDefaultsAndWarns()
        {
            CardCatalogSO catalog = Create<CardCatalogSO>();
            catalog.cards = new[] { CreateCard(CardKind.Person) };

            CardCatalogBuildResult result = catalog.Build();

            Assert.IsFalse(result.HasErrors);
            Assert.AreEqual(10, result.Catalog.All.Count);
            Assert.Greater(result.Warnings.Count, 0);
        }

        [Test]
        public void Build_RejectsDuplicateKinds()
        {
            CardCatalogSO catalog = Create<CardCatalogSO>();
            catalog.cards = new[]
            {
                CreateCard(CardKind.Person),
                CreateCard(CardKind.Person)
            };

            CardCatalogBuildResult result = catalog.Build();

            Assert.IsTrue(result.HasErrors);
        }

        [Test]
        public void Build_WarnsForPlaceholderCards()
        {
            CardDefinitionSO placeholder = CreateCard(CardKind.Fool);
            placeholder.behaviorConfigured = true;
            placeholder.strengthSource = CardStrengthSource.Constant;
            placeholder.constantStrength = 2;
            placeholder.effectKind = CardEffectKind.None;
            placeholder.isPlaceholder = true;
            placeholder.effectDescription = "effect TBD";

            CardCatalogSO catalog = Create<CardCatalogSO>();
            catalog.cards = new[] { placeholder };

            CardCatalogBuildResult result = catalog.Build();

            Assert.IsFalse(result.HasErrors);
            StringAssert.Contains("placeholder", string.Join(" ", result.Warnings));
        }

        [Test]
        public void ShippedCardAssets_MatchCoreDefaults()
        {
            CardCatalogSO catalog = AssetDatabase.LoadAssetAtPath<CardCatalogSO>(
                "Assets/Battle/Data/CardCatalog.asset");
            Assert.IsNotNull(catalog, "CardCatalog.asset is missing.");

            CardCatalogBuildResult result = catalog.Build();
            Assert.IsFalse(result.HasErrors, string.Join(" ", result.Errors));
            Assert.AreEqual(0, result.Warnings.Count, string.Join(" ", result.Warnings));

            IReadOnlyList<string> issues = BattleCatalogValidator.Validate(
                result.Catalog, CardEffectRegistry.Default);
            Assert.AreEqual(0, issues.Count, string.Join(" ", issues));

            foreach (CardDefinition expected in CardCatalog.Default.All)
            {
                CardDefinition actual = result.Catalog.Get(expected.Kind);
                string label = expected.Kind.ToString();

                Assert.AreEqual(expected.StrengthSource, actual.StrengthSource, label + " strength source");
                Assert.AreEqual(expected.ConstantStrength, actual.ConstantStrength, label + " constant strength");
                Assert.AreEqual(expected.StrengthBonus, actual.StrengthBonus, label + " strength bonus");
                Assert.AreEqual(expected.Effect, actual.Effect, label + " effect");
                Assert.AreEqual(expected.EffectMagnitude, actual.EffectMagnitude, label + " effect magnitude");
                Assert.AreEqual(expected.EffectMagnitude2, actual.EffectMagnitude2, label + " effect magnitude 2");
                Assert.AreEqual(expected.IsBuddhaClass, actual.IsBuddhaClass, label + " Buddha class");
            }
        }

        private CardDefinitionSO CreateCard(CardKind kind)
        {
            CardDefinitionSO card = Create<CardDefinitionSO>();
            card.kind = kind;
            card.displayName = kind.ToString();
            return card;
        }

        private T Create<T>() where T : ScriptableObject
        {
            T instance = ScriptableObject.CreateInstance<T>();
            _created.Add(instance);
            return instance;
        }
    }
}
