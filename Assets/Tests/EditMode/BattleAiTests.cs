using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleAiTests
    {
        private static BattleAiView View(
            CardKind[] hand,
            CardKind[] opponentDeck = null,
            CardKind[] opponentPlayed = null,
            CardKind[] opponentDiscards = null)
        {
            return new BattleAiView(
                hand,
                opponentDeck ?? new[] { CardKind.Person, CardKind.Person, CardKind.Statue, CardKind.Statue, CardKind.Fool },
                opponentPlayed ?? new CardKind[0],
                opponentDiscards ?? new CardKind[0]);
        }

        [Test]
        public void ChooseCardIndex_PrefersCorpseWhenOpponentStillHasPerson()
        {
            BattleAiView view = View(new[] { CardKind.Statue, CardKind.Fool, CardKind.Corpse });

            Assert.AreEqual(2, BattleAi.ChooseCardIndex(view));
        }

        [Test]
        public void ChooseCardIndex_PrefersChildOverStatue()
        {
            BattleAiView view = View(new[] { CardKind.Statue, CardKind.Child });

            Assert.AreEqual(1, BattleAi.ChooseCardIndex(view));
        }

        [Test]
        public void ChooseCardIndex_PrefersPersonOverChild()
        {
            BattleAiView view = View(new[] { CardKind.Child, CardKind.Person });

            Assert.AreEqual(1, BattleAi.ChooseCardIndex(view));
        }

        [Test]
        public void ChooseCardIndex_PrefersPersonWhenNoPersonRemaining()
        {
            BattleAiView view = View(
                new[] { CardKind.Statue, CardKind.Person },
                opponentDeck: new[] { CardKind.Statue, CardKind.Statue, CardKind.Fool },
                opponentPlayed: new CardKind[0]);

            Assert.AreEqual(1, BattleAi.ChooseCardIndex(view));
        }

        [Test]
        public void ChooseCardIndex_UsesStatueWhenNoPerson()
        {
            BattleAiView view = View(
                new[] { CardKind.Corpse, CardKind.Statue },
                opponentDeck: new[] { CardKind.Statue, CardKind.Statue, CardKind.Fool });

            Assert.AreEqual(1, BattleAi.ChooseCardIndex(view));
        }

        [Test]
        public void ChooseCardIndex_AvoidsFoolWhenStatueAvailable()
        {
            BattleAiView view = View(
                new[] { CardKind.Fool, CardKind.Statue },
                opponentDeck: new[] { CardKind.Statue, CardKind.Statue, CardKind.Corpse });

            Assert.AreEqual(1, BattleAi.ChooseCardIndex(view));
        }

        [Test]
        public void ChooseCardIndex_FallsBackToCorpse()
        {
            BattleAiView view = View(new[] { CardKind.Corpse });

            Assert.AreEqual(0, BattleAi.ChooseCardIndex(view));
        }

        [Test]
        public void ChooseCardIndex_FallsBackToFool()
        {
            BattleAiView view = View(new[] { CardKind.Fool });

            Assert.AreEqual(0, BattleAi.ChooseCardIndex(view));
        }

        [Test]
        public void EmptyHand_ReturnsMinusOne()
        {
            BattleAiView view = View(new CardKind[0]);

            Assert.AreEqual(-1, BattleAi.ChooseCardIndex(view));
        }

        [Test]
        public void NullView_ReturnsMinusOne()
        {
            Assert.AreEqual(-1, BattleAi.ChooseCardIndex(null));
        }
    }
}
