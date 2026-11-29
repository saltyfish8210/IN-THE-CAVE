using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class DeckInspectionFormatterTests
    {
        [Test]
        public void Format_ShowsHandsUnusedAndPairHistory()
        {
            PairResolution pair = PairResolutionRules.Resolve(
                1, CardKind.Corpse, CardKind.Statue,
                5, 5, 5, 5,
                BattleConfig.Default, CardCatalog.Default, CardEffectRegistry.Default);

            DeckInspectionInfo info = new DeckInspectionInfo
            {
                Cards = CardCatalog.Default,
                Config = BattleConfig.Default,
                EnemyName = "The Stupid",
                RoundNumber = 1,
                PlayerDeck = BattleFixtures.PlayerDeck,
                EnemyDeck = BattleFixtures.EnemyDeck,
                PlayerHand = new[] { CardKind.Person, CardKind.Statue, CardKind.Corpse },
                EnemyHand = new[] { CardKind.Person, CardKind.Statue, CardKind.Fool },
                PlayerUnused = new[] { CardKind.Person, CardKind.Statue },
                EnemyUnused = new[] { CardKind.Person, CardKind.Statue },
                Pairs = new[] { pair }
            };

            string text = DeckInspectionFormatter.Format(info);

            StringAssert.Contains("ROUND 1", text);
            StringAssert.Contains("HANDS (public)", text);
            StringAssert.Contains("UNUSED THIS ROUND", text);
            StringAssert.Contains("PAIRS THIS ROUND", text);
            StringAssert.Contains("CORPSE", text);
            StringAssert.DoesNotContain("DISCARDED", text);
        }

        [Test]
        public void FormatComposition_CountsDuplicates()
        {
            Assert.AreEqual("MORTAL x2   STATUE x1",
                DeckInspectionFormatter.FormatComposition(
                    new[] { CardKind.Person, CardKind.Person, CardKind.Statue },
                    CardCatalog.Default));
        }

        [Test]
        public void FormatSequence_EmptyIsDash()
        {
            Assert.AreEqual("-", DeckInspectionFormatter.FormatSequence(new CardKind[0]));
        }
    }
}
