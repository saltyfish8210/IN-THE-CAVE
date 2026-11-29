using System.Linq;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleAiTests
    {
        private static BattleAiView View(
            CardKind[] own,
            CardKind[] opponent,
            int ownHope = 5,
            int ownFaith = 5,
            int opponentHope = 5,
            int opponentFaith = 5)
        {
            return new BattleAiView(
                BattleSide.Player, 1,
                own, opponent,
                ownHope, ownFaith,
                opponentHope, opponentFaith,
                own, opponent);
        }

        [Test]
        public void ChooseOrder_ReturnsAValidPermutation()
        {
            BattleAiView view = View(
                new[] { CardKind.Person, CardKind.Statue, CardKind.Corpse },
                new[] { CardKind.Person, CardKind.Statue, CardKind.Fool });

            var order = BattleAi.ChooseOrder(
                view, BattleConfig.Default, CardCatalog.Default, CardEffectRegistry.Default);

            Assert.IsTrue(BattleOrder.IsValid(order, 3));
        }

        [Test]
        public void ChooseOrder_EmptyHandReturnsEmpty()
        {
            BattleAiView view = View(new CardKind[0], new CardKind[0]);

            var order = BattleAi.ChooseOrder(
                view, BattleConfig.Default, CardCatalog.Default, CardEffectRegistry.Default);

            Assert.AreEqual(0, order.Count);
        }

        [Test]
        public void ChooseOrder_IsDeterministicWithoutRng()
        {
            BattleAiView view = View(
                new[] { CardKind.Person, CardKind.Statue, CardKind.Child },
                new[] { CardKind.Person, CardKind.Corpse, CardKind.Statue });

            var first = BattleAi.ChooseOrder(
                view, BattleConfig.Default, CardCatalog.Default, CardEffectRegistry.Default);
            var second = BattleAi.ChooseOrder(
                view, BattleConfig.Default, CardCatalog.Default, CardEffectRegistry.Default);

            CollectionAssert.AreEqual(first, second);
        }

        [Test]
        public void RiskStyles_CanChooseDifferentOrders()
        {
            BattleAiView view = View(
                new[] { CardKind.Silence, CardKind.HeadlessBuddha, CardKind.GiantBuddha },
                new[] { CardKind.Person, CardKind.Corpse, CardKind.Silence },
                ownHope: 4, ownFaith: 4, opponentHope: 5, opponentFaith: 3);

            var conservative = BattleAi.ChooseOrder(
                view, BattleConfig.Default, CardCatalog.Default, CardEffectRegistry.Default,
                null, new BattleEnemyAiProfile(
                    BattleAiOrderStyle.Adaptive, string.Empty, BattleAiRiskStyle.Conservative));
            var aggressive = BattleAi.ChooseOrder(
                view, BattleConfig.Default, CardCatalog.Default, CardEffectRegistry.Default,
                null, new BattleEnemyAiProfile(
                    BattleAiOrderStyle.Adaptive, string.Empty, BattleAiRiskStyle.Aggressive));
            var perfect = BattleAi.ChooseOrder(
                view, BattleConfig.Default, CardCatalog.Default, CardEffectRegistry.Default,
                null, new BattleEnemyAiProfile(
                    BattleAiOrderStyle.Adaptive, string.Empty, BattleAiRiskStyle.Perfect));

            Assert.IsTrue(BattleOrder.IsValid(conservative, 3));
            Assert.IsTrue(BattleOrder.IsValid(aggressive, 3));
            CollectionAssert.AreNotEqual(conservative, aggressive);
            CollectionAssert.AreEqual(conservative, perfect);
        }

        [Test]
        public void ChooseOrder_HandlesDuplicateCards()
        {
            BattleAiView view = View(
                new[] { CardKind.Person, CardKind.Person, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Person, CardKind.Fool });

            var order = BattleAi.ChooseOrder(
                view, BattleConfig.Default, CardCatalog.Default, CardEffectRegistry.Default,
                new BattleRng(42));

            Assert.IsTrue(BattleOrder.IsValid(order, 3));
        }

        [Test]
        public void StrengthDescending_SortsByCurrentStrength()
        {
            BattleAiView view = View(
                new[] { CardKind.Corpse, CardKind.Person, CardKind.Child },
                new[] { CardKind.Person, CardKind.Statue, CardKind.Fool });

            var order = BattleAi.ChooseOrder(
                view, BattleConfig.Default, CardCatalog.Default, CardEffectRegistry.Default,
                null, new BattleEnemyAiProfile(BattleAiOrderStyle.StrengthDescending, "x"));

            CollectionAssert.AreEqual(new[] { 2, 1, 0 }, order);
        }

        [Test]
        public void StrengthAscending_SortsByCurrentStrength()
        {
            BattleAiView view = View(
                new[] { CardKind.Corpse, CardKind.Person, CardKind.Child },
                new[] { CardKind.Person, CardKind.Statue, CardKind.Fool });

            var order = BattleAi.ChooseOrder(
                view, BattleConfig.Default, CardCatalog.Default, CardEffectRegistry.Default,
                null, new BattleEnemyAiProfile(BattleAiOrderStyle.StrengthAscending, "x"));

            CollectionAssert.AreEqual(new[] { 0, 1, 2 }, order);
        }

        [Test]
        public void ChildLast_PutsChildAtTheEnd()
        {
            BattleAiView view = View(
                new[] { CardKind.Child, CardKind.Person, CardKind.Corpse },
                new[] { CardKind.Person, CardKind.Statue, CardKind.Fool });

            var order = BattleAi.ChooseOrder(
                view, BattleConfig.Default, CardCatalog.Default, CardEffectRegistry.Default,
                null, new BattleEnemyAiProfile(BattleAiOrderStyle.ChildLast, "x"));

            CollectionAssert.AreEqual(new[] { 1, 2, 0 }, order);
        }

        [Test]
        public void RandomStyle_ReturnsValidPermutation()
        {
            BattleAiView view = View(
                new[] { CardKind.Person, CardKind.Statue, CardKind.Corpse },
                new[] { CardKind.Person, CardKind.Statue, CardKind.Fool });

            var order = BattleAi.ChooseOrder(
                view, BattleConfig.Default, CardCatalog.Default, CardEffectRegistry.Default,
                new BattleRng(42), new BattleEnemyAiProfile(BattleAiOrderStyle.Random, "x"));

            Assert.IsTrue(BattleOrder.IsValid(order, 3));
        }

        [Test]
        public void ProfileDefaults_OnlyStupidHasSpecialPersonality()
        {
            Assert.AreEqual(BattleAiOrderStyle.StrengthDescending,
                BattleEnemyAiProfileDefaults.For("the stupid").OrderStyle);
            Assert.IsNotEmpty(BattleEnemyAiProfileDefaults.For("the stupid").PersonalityPrompt);

            Assert.AreEqual(BattleAiOrderStyle.Adaptive,
                BattleEnemyAiProfileDefaults.For("the little").OrderStyle);
            Assert.AreEqual(BattleAiOrderStyle.Adaptive,
                BattleEnemyAiProfileDefaults.For("the lost").OrderStyle);
            Assert.AreEqual(BattleAiOrderStyle.Adaptive,
                BattleEnemyAiProfileDefaults.For("the sorrowful").OrderStyle);
            Assert.AreEqual(BattleAiOrderStyle.Adaptive,
                BattleEnemyAiProfileDefaults.For("leader").OrderStyle);

            Assert.IsEmpty(BattleEnemyAiProfileDefaults.For("the little").PersonalityPrompt);
            Assert.IsEmpty(BattleEnemyAiProfileDefaults.For("leader").PersonalityPrompt);
        }

        [Test]
        public void BattleSimulation_MatchesEnginePairResults()
        {
            CardKind[] playerHand = { CardKind.Person, CardKind.Statue, CardKind.Corpse };
            CardKind[] enemyHand = { CardKind.Statue, CardKind.Person, CardKind.Fool };
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                playerHand, new[] { CardKind.Person, CardKind.Statue },
                enemyHand, new[] { CardKind.Person, CardKind.Statue });
            engine.StartBattle();
            BattleFixtures.LockIdentity(engine);

            SimulationResult simulation = BattleSimulation.SimulateRound(
                engine.GetHand(BattleSide.Player).ToArray(),
                engine.GetHand(BattleSide.Enemy).ToArray(),
                new[] { 0, 1, 2 },
                new[] { 0, 1, 2 },
                5, 5, 5, 5,
                BattleConfig.Default,
                CardCatalog.Default,
                CardEffectRegistry.Default);

            while (engine.CanResolveNextPair)
            {
                engine.ResolveNextPair();
            }

            Assert.AreEqual(engine.ResolvedPairs.Count, simulation.PairsPlayed);
            Assert.AreEqual(engine.Player.Hope, simulation.PlayerHope);
            Assert.AreEqual(engine.Player.Faith, simulation.PlayerFaith);
            Assert.AreEqual(engine.Enemy.Hope, simulation.EnemyHope);
            Assert.AreEqual(engine.Enemy.Faith, simulation.EnemyFaith);

            for (int i = 0; i < simulation.PairsPlayed; i++)
            {
                Assert.AreEqual(engine.ResolvedPairs[i].PlayerCard, simulation.Pairs[i].PlayerCard);
                Assert.AreEqual(engine.ResolvedPairs[i].EnemyCard, simulation.Pairs[i].EnemyCard);
                Assert.AreEqual(engine.ResolvedPairs[i].Outcome, simulation.Pairs[i].Outcome);
            }
        }
    }
}
