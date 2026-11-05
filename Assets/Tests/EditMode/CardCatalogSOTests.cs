using System;
using System.Collections.Generic;
using System.Linq;
using InTheCave.Battle.Content;
using InTheCave.Battle.Core;
using NUnit.Framework;
using UnityEngine;

namespace InTheCave.Battle.Tests
{
    public class CardCatalogSOTests
    {
        private readonly List<ScriptableObject> _created = new List<ScriptableObject>();

        [TearDown]
        public void Cleanup()
        {
            foreach (ScriptableObject created in _created)
            {
                if (created != null)
                {
                    UnityEngine.Object.DestroyImmediate(created);
                }
            }
            _created.Clear();
        }

        [Test]
        public void Build_ConvertsAllCards()
        {
            CardCatalogSO catalog = CreateCatalog();
            List<CardDefinitionSO> cards = new List<CardDefinitionSO>();
            foreach (CardKind kind in Enum.GetValues(typeof(CardKind)))
            {
                cards.Add(CreateCard(kind, "NAME_" + kind, CardAiRole.CounterPerson, 3));
            }
            catalog.cards = cards.ToArray();

            CardCatalogBuildResult result = catalog.Build();

            Assert.IsEmpty(result.Errors);
            Assert.IsEmpty(result.Warnings);
            Assert.AreEqual("NAME_Corpse", result.Catalog.Get(CardKind.Corpse).DisplayName);
            Assert.AreEqual(CardAiRole.CounterPerson,
                result.Catalog.Get(CardKind.Corpse).AiProfile.Role);
            Assert.AreEqual(3, result.Catalog.Get(CardKind.Corpse).AiProfile.Priority);
        }

        [Test]
        public void Build_ReportsDuplicateKinds()
        {
            CardCatalogSO catalog = CreateCatalog();
            catalog.cards = new[]
            {
                CreateCard(CardKind.Person, "MORTAL"),
                CreateCard(CardKind.Person, "MORTAL 2")
            };

            CardCatalogBuildResult result = catalog.Build();

            Assert.IsTrue(result.Errors.Any(
                error => error.Contains("Duplicate CardKind: Person")));
        }

        [Test]
        public void Build_ReportsMissingKindsAsWarnings()
        {
            CardCatalogSO catalog = CreateCatalog();
            catalog.cards = new[] { CreateCard(CardKind.Person, "MORTAL") };

            CardCatalogBuildResult result = catalog.Build();

            Assert.IsTrue(result.Warnings.Any(
                warning => warning.Contains("No CardDefinitionSO for Statue")));
            Assert.AreEqual("STATUE", result.Catalog.Get(CardKind.Statue).DisplayName);
        }

        [Test]
        public void Build_ReportsEmptyDisplayName()
        {
            CardCatalogSO catalog = CreateCatalog();
            catalog.cards = new[] { CreateCard(CardKind.Person, "   ") };

            CardCatalogBuildResult result = catalog.Build();

            Assert.IsTrue(result.Errors.Any(
                error => error.Contains("empty display name")));
        }

        private CardCatalogSO CreateCatalog()
        {
            CardCatalogSO catalog = ScriptableObject.CreateInstance<CardCatalogSO>();
            _created.Add(catalog);
            return catalog;
        }

        private CardDefinitionSO CreateCard(
            CardKind kind,
            string displayName,
            CardAiRole role = CardAiRole.Safe,
            int priority = 0)
        {
            CardDefinitionSO card = ScriptableObject.CreateInstance<CardDefinitionSO>();
            card.kind = kind;
            card.displayName = displayName;
            card.aiRole = role;
            card.aiPriority = priority;
            _created.Add(card);
            return card;
        }
    }
}
