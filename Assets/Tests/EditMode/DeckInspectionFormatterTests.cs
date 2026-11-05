using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class DeckInspectionFormatterTests
    {
        [Test]
        public void Format_IncludesAllSections()
        {
            DeckInspectionInfo info = new DeckInspectionInfo
            {
                PlayerDeck = new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.Corpse },
                EnemyDeck = new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.Child },
                PlayerPlayed = new[] { CardKind.Person },
                EnemyPlayed = new[] { CardKind.Statue },
                PlayerDiscards = new CardKind[0],
                EnemyDiscards = new[] { CardKind.Fool },
                PlayerHandCount = 3,
                EnemyHandCount = 2,
                PlayerDrawCount = 2,
                EnemyDrawCount = 3
            };

            string text = DeckInspectionFormatter.Format(info);

            StringAssert.Contains("YOUR DECK (5)", text);
            StringAssert.Contains("MORTAL x2", text);
            StringAssert.Contains("STATUE x2", text);
            StringAssert.Contains("CORPSE x1", text);
            StringAssert.Contains("CHILD x1", text);
            StringAssert.Contains("PLAYED", text);
            StringAssert.Contains("You:   MORTAL", text);
            StringAssert.Contains("Enemy: STATUE", text);
            StringAssert.Contains("DISCARDED", text);
            StringAssert.Contains("Enemy: FOOL", text);
            StringAssert.Contains("HANDS", text);
            StringAssert.Contains("3 cards, 2 left in deck", text);
        }

        [Test]
        public void Format_UsesEnemyNameInsteadOfEnemy()
        {
            DeckInspectionInfo info = new DeckInspectionInfo
            {
                EnemyName = "The Lost",
                PlayerDeck = new[] { CardKind.Person },
                EnemyDeck = new[] { CardKind.Darkness },
                PlayerPlayed = new CardKind[0],
                EnemyPlayed = new[] { CardKind.Statue },
                PlayerDiscards = new CardKind[0],
                EnemyDiscards = new[] { CardKind.Darkness },
                PlayerHandCount = 2,
                EnemyHandCount = 1,
                PlayerDrawCount = 0,
                EnemyDrawCount = 1
            };

            string text = DeckInspectionFormatter.Format(info);

            StringAssert.Contains("The Lost: STATUE", text);
            StringAssert.Contains("The Lost: DARKNESS", text);
            Assert.IsFalse(text.Contains("Enemy:"));
        }

        [Test]
        public void FormatComposition_EmptyDeck()
        {
            Assert.AreEqual("-", DeckInspectionFormatter.FormatComposition(new CardKind[0]));
            Assert.AreEqual("-", DeckInspectionFormatter.FormatComposition(null));
        }

        [Test]
        public void FormatSequence_UsesCardNames()
        {
            Assert.AreEqual(
                "MORTAL, CHILD",
                DeckInspectionFormatter.FormatSequence(new[] { CardKind.Person, CardKind.Child }));
            Assert.AreEqual("-", DeckInspectionFormatter.FormatSequence(new CardKind[0]));
        }
    }
}
