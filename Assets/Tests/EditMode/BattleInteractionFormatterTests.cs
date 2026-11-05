using System.Linq;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleInteractionFormatterTests
    {
        [Test]
        public void BaseDeckVsLittle_ListsOnlyPossibleInteractions()
        {
            var playerDeck = BattleContent.PlayerDeck;
            var enemyDeck = BattleContent.GetEnemyDefinition("the little").Deck;

            var lines = BattleInteractionFormatter.Format(playerDeck, enemyDeck);

            Assert.AreEqual(5, lines.Count);
            Assert.IsTrue(lines.Any(l => l.Contains("MORTAL vs MORTAL")));
            Assert.IsTrue(lines.Any(l => l.Contains("MORTAL vs STATUE")));
            Assert.IsTrue(lines.Any(l => l.Contains("MORTAL vs CORPSE")));
            Assert.IsTrue(lines.Any(l => l.Contains("CHILD vs STATUE")));
            Assert.IsTrue(lines.Any(l => l.Contains("CHILD vs CORPSE")));
            Assert.IsFalse(lines.Any(l => l.Contains("CHILD vs MORTAL")));
            Assert.IsFalse(lines.Any(l => l.Contains("BUDDHA HEAD")));
            Assert.IsFalse(lines.Any(l => l.Contains("PEACE")));
        }

        [Test]
        public void LeaderBattle_ListsResoluteInteractions()
        {
            var leader = BattleContent.GetEnemyDefinition("leader");

            var lines = BattleInteractionFormatter.Format(leader.PlayerDeck, leader.Deck);

            Assert.AreEqual(6, lines.Count);
            Assert.IsTrue(lines.Any(l => l.Contains("MORTAL vs MORTAL")));
            Assert.IsTrue(lines.Any(l => l.Contains("MORTAL vs STATUE")));
            Assert.IsTrue(lines.Any(l => l.Contains("MORTAL vs CORPSE")));
            Assert.IsTrue(lines.Any(l => l.Contains("GIANT BUDDHA vs MORTAL")));
            Assert.IsTrue(lines.Any(l => l.Contains("RESOLUTE vs STATUE")));
            Assert.IsTrue(lines.Any(l => l.Contains("RESOLUTE vs GIANT BUDDHA")));
            Assert.IsTrue(lines.Any(l => l.Contains("loses 2 FAITH")));
        }

        [Test]
        public void NoPossibleInteractions_ReturnsFallbackText()
        {
            var deck = new[]
            {
                CardKind.Resolute, CardKind.Resolute,
                CardKind.HeadlessBuddha, CardKind.HeadlessBuddha
            };

            var lines = BattleInteractionFormatter.Format(deck, deck);

            Assert.AreEqual(0, lines.Count);
            StringAssert.Contains("No card interactions", BattleInteractionFormatter.FormatText(deck, deck));
        }

        [Test]
        public void DuplicateCardKinds_DoNotDuplicateRules()
        {
            var playerDeck = new[] { CardKind.Person, CardKind.Person, CardKind.Corpse };
            var enemyDeck = new[] { CardKind.Statue, CardKind.Statue, CardKind.Person };

            var lines = BattleInteractionFormatter.Format(playerDeck, enemyDeck);

            Assert.AreEqual(3, lines.Count);
            Assert.AreEqual(1, lines.Count(l => l.Contains("MORTAL vs MORTAL")));
            Assert.AreEqual(1, lines.Count(l => l.Contains("MORTAL vs STATUE")));
            Assert.AreEqual(1, lines.Count(l => l.Contains("MORTAL vs CORPSE")));
        }
    }
}
