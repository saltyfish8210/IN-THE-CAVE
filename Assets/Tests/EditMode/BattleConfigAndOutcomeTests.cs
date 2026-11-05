using System;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleConfigAndOutcomeTests
    {
        [Test]
        public void Constructor_RejectsDeckSmallerThanMinimum()
        {
            CardKind[] shortDeck = BattleFixtures.Repeat(CardKind.Person, 3);
            CardKind[] validDeck = BattleFixtures.Repeat(CardKind.Person, 5);

            Assert.Throws<ArgumentException>(() =>
                new BattleEngine(BattleConfig.Default, 1, shortDeck, validDeck));
        }

        [Test]
        public void StartingHope_IsTwoForBothSides()
        {
            BattleEngine engine = BattleFixtures.CreateEngine();
            engine.StartBattle();

            Assert.AreEqual(2, engine.Player.Hope);
            Assert.AreEqual(2, engine.Enemy.Hope);
        }

        [Test]
        public void StartingFaith_IsThreeForBothSides()
        {
            BattleEngine engine = BattleFixtures.CreateEngine();
            engine.StartBattle();

            Assert.AreEqual(3, engine.Player.Faith);
            Assert.AreEqual(3, engine.Enemy.Faith);
        }

        [Test]
        public void Darkness_WithFullFaith_DoesNotDepleteHope()
        {
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                new[] { CardKind.Darkness, CardKind.Person, CardKind.Person },
                new[] { CardKind.Person, CardKind.Person },
                new[] { CardKind.Statue, CardKind.Person, CardKind.Person },
                new[] { CardKind.Person, CardKind.Person });

            engine.StartBattle();
            Assert.AreEqual(2, engine.Player.Hope);
            Assert.AreEqual(2, engine.Enemy.Hope);

            engine.CommitCard(BattleSide.Player, 0);
            engine.CommitCard(BattleSide.Enemy, 0);
            engine.ResolveTurn();

            // 黑暗：自己 FAITH-1、对方 FAITH-2；佛像没有单独效果。
            Assert.AreEqual(2, engine.Player.Hope);
            Assert.AreEqual(2, engine.Player.Faith);
            Assert.AreEqual(2, engine.Enemy.Hope);
            Assert.AreEqual(1, engine.Enemy.Faith);
        }

        [Test]
        public void Draw_WhenBothSidesHaveZeroHopeAndFaith()
        {
            BattleEngine engine = CreateNoEffectTurn();
            SetState(engine, BattleSide.Player, 0, 0);
            SetState(engine, BattleSide.Enemy, 0, 0);

            engine.ResolveTurn();

            Assert.AreEqual(BattleOutcome.Draw, engine.Outcome);
        }

        [Test]
        public void PlayerWin_WhenEnemyHasZeroHopeAndFaith()
        {
            BattleEngine engine = CreateNoEffectTurn();
            SetState(engine, BattleSide.Enemy, 0, 0);

            engine.ResolveTurn();

            Assert.AreEqual(BattleOutcome.PlayerWin, engine.Outcome);
        }

        [Test]
        public void EnemyWin_WhenPlayerHasZeroHopeAndFaith()
        {
            BattleEngine engine = CreateNoEffectTurn();
            SetState(engine, BattleSide.Player, 0, 0);

            engine.ResolveTurn();

            Assert.AreEqual(BattleOutcome.EnemyWin, engine.Outcome);
        }

        [Test]
        public void HopeZeroWithoutFaithZero_DoesNotEndBattle()
        {
            BattleEngine engine = CreateNoEffectTurn();
            SetState(engine, BattleSide.Enemy, 0, 3);

            engine.ResolveTurn();

            Assert.AreEqual(BattleOutcome.None, engine.Outcome);
            Assert.AreEqual(BattlePhase.TurnResolved, engine.Phase);
        }

        private static BattleEngine CreateNoEffectTurn()
        {
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                BattleFixtures.Repeat(CardKind.Resolute, 3),
                BattleFixtures.Repeat(CardKind.Resolute, 2),
                BattleFixtures.Repeat(CardKind.Resolute, 3),
                BattleFixtures.Repeat(CardKind.Resolute, 2));

            engine.StartBattle();
            Assert.IsTrue(engine.CommitCard(BattleSide.Player, 0));
            Assert.IsTrue(engine.CommitCard(BattleSide.Enemy, 0));
            return engine;
        }

        private static void SetState(BattleEngine engine, BattleSide side, int hope, int faith)
        {
            BattleSideState state = engine.GetSideState(side);
            state.Hope = hope;
            state.Faith = faith;
        }
    }
}
