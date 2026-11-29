using System.Collections.Generic;
using System.Linq;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleEngineTests
    {
        [Test]
        public void StartBattle_DealsThreeAndKeepsTwoUnused()
        {
            BattleEngine engine = BattleFixtures.CreateEngine();

            engine.StartBattle();

            Assert.AreEqual(BattlePhase.OrderChoose, engine.Phase);
            Assert.AreEqual(3, engine.Player.HandCount);
            Assert.AreEqual(3, engine.Enemy.HandCount);
            Assert.AreEqual(2, engine.Player.UnusedCount);
            Assert.AreEqual(2, engine.Enemy.UnusedCount);
            Assert.AreEqual(3, engine.GetHand(BattleSide.Player).Count);
            Assert.AreEqual(3, engine.GetHand(BattleSide.Enemy).Count);
            Assert.IsTrue(engine.Log.Any(e => e.Type == BattleEventType.HandsDealt));
        }

        [Test]
        public void Orders_StayHiddenUntilBothSidesLock()
        {
            BattleEngine engine = BattleFixtures.CreateEngine();
            engine.StartBattle();

            Assert.IsNull(engine.GetRevealedOrder(BattleSide.Player));
            Assert.IsTrue(engine.TryLockOrder(BattleSide.Player, new[] { 0, 1, 2 }));
            Assert.IsNull(engine.GetRevealedOrder(BattleSide.Enemy));
            Assert.IsFalse(engine.AreOrdersRevealed);

            BattleEvent playerLock = engine.Log.Last(e => e.Type == BattleEventType.OrderLocked);
            Assert.AreEqual(BattleEventVisibility.PlayerOnly, playerLock.Visibility);

            Assert.IsTrue(engine.TryLockOrder(BattleSide.Enemy, new[] { 2, 1, 0 }));
            BattleEvent enemyLock = engine.Log.Last(e => e.Type == BattleEventType.OrderLocked);
            Assert.AreEqual(BattleEventVisibility.EnemyOnly, enemyLock.Visibility);
            StringAssert.DoesNotContain("MORTAL", enemyLock.Message);
            StringAssert.DoesNotContain("STATUE", enemyLock.Message);

            Assert.IsTrue(engine.AreOrdersRevealed);
            CollectionAssert.AreEqual(new[] { 0, 1, 2 }, engine.GetRevealedOrder(BattleSide.Player));
            CollectionAssert.AreEqual(new[] { 2, 1, 0 }, engine.GetRevealedOrder(BattleSide.Enemy));
            Assert.IsTrue(engine.Log.Any(e => e.Type == BattleEventType.OrdersRevealed));
        }

        [Test]
        public void OrderValidation_IsAtomicAndRejectsBadPermutations()
        {
            BattleEngine engine = BattleFixtures.CreateEngine();
            engine.StartBattle();

            Assert.IsFalse(engine.TryLockOrder(BattleSide.Player, null));
            Assert.IsFalse(engine.TryLockOrder(BattleSide.Player, new[] { 0, 1 }));
            Assert.IsFalse(engine.TryLockOrder(BattleSide.Player, new[] { 0, 0, 1 }));
            Assert.IsFalse(engine.TryLockOrder(BattleSide.Player, new[] { 0, 1, 3 }));
            Assert.IsFalse(engine.TryLockOrder(BattleSide.Player, new[] { -1, 0, 1 }));
            Assert.IsTrue(engine.CanLockOrder(BattleSide.Player));

            Assert.IsTrue(engine.TryLockOrder(BattleSide.Player, new[] { 0, 1, 2 }));
            Assert.IsFalse(engine.CanLockOrder(BattleSide.Player));
            Assert.IsFalse(engine.TryLockOrder(BattleSide.Player, new[] { 2, 1, 0 }));
        }

        [Test]
        public void ResolveAllPairs_UsesLockedOrderLeftToRight()
        {
            CardKind[] playerHand = { CardKind.Person, CardKind.Statue, CardKind.Corpse };
            CardKind[] enemyHand = { CardKind.Statue, CardKind.Person, CardKind.Fool };
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                playerHand, new[] { CardKind.Person, CardKind.Statue },
                enemyHand, new[] { CardKind.Person, CardKind.Statue });
            engine.StartBattle();

            Assert.IsTrue(engine.TryLockOrder(BattleSide.Player, new[] { 2, 0, 1 }));
            Assert.IsTrue(engine.TryLockOrder(BattleSide.Enemy, new[] { 1, 2, 0 }));

            while (engine.CanResolveNextPair)
            {
                engine.ResolveNextPair();
            }

            Assert.AreEqual(3, engine.ResolvedPairs.Count);
            int[] playerExpected = { 2, 0, 1 };
            int[] enemyExpected = { 1, 2, 0 };
            for (int i = 0; i < 3; i++)
            {
                Assert.AreEqual(playerHand[playerExpected[i]], engine.ResolvedPairs[i].PlayerCard, "player pair " + i);
                Assert.AreEqual(enemyHand[enemyExpected[i]], engine.ResolvedPairs[i].EnemyCard, "enemy pair " + i);
            }
        }

        [Test]
        public void ResolveNextPair_UsesUpdatedResourcesForLaterPairs()
        {
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                new[] { CardKind.Person, CardKind.Statue, CardKind.Corpse },
                new[] { CardKind.Person, CardKind.Statue },
                new[] { CardKind.Statue, CardKind.Person, CardKind.Fool },
                new[] { CardKind.Person, CardKind.Statue });
            engine.StartBattle();
            BattleFixtures.LockIdentity(engine);

            PairResolution first = engine.ResolveNextPair();
            Assert.AreEqual(PairOutcome.Tie, first.Outcome);
            Assert.AreEqual(5, first.PlayerStrength);
            Assert.AreEqual(5, first.EnemyStrength);
            Assert.AreEqual(4, engine.Player.Faith);
            Assert.AreEqual(4, engine.Enemy.Faith);

            PairResolution second = engine.ResolveNextPair();
            Assert.AreEqual(PairOutcome.EnemyWin, second.Outcome);
            Assert.AreEqual(4, second.PlayerStrength); // STATUE uses the reduced FAITH
            Assert.AreEqual(5, second.EnemyStrength);  // PERSON uses HOPE
            Assert.AreEqual(2, engine.Player.Faith);

            PairResolution third = engine.ResolveNextPair();
            Assert.AreEqual(PairOutcome.EnemyWin, third.Outcome);
            Assert.AreEqual(1, third.PlayerStrength);
            Assert.AreEqual(3, third.EnemyStrength);
            Assert.AreEqual(4, engine.Player.Hope); // corpse self-loss + base loss depleted FAITH
            Assert.AreEqual(5, engine.Player.Faith);

            Assert.AreEqual(BattlePhase.RoundEnd, engine.Phase);
            Assert.AreEqual(3, engine.ResolvedPairs.Count);
        }

        [Test]
        public void HopeZero_EndsTheBattleImmediately()
        {
            BattleConfig config = new BattleConfig(startingHope: 1, startingFaith: 1);
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                new[] { CardKind.Person, CardKind.Statue, CardKind.Corpse },
                new[] { CardKind.Person, CardKind.Statue },
                new[] { CardKind.GiantBuddha, CardKind.Person, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Statue },
                config: config);
            engine.StartBattle();
            BattleFixtures.LockIdentity(engine);

            PairResolution pair = engine.ResolveNextPair();

            Assert.AreEqual(PairOutcome.EnemyWin, pair.Outcome);
            Assert.AreEqual(0, engine.Player.Hope);
            Assert.AreEqual(BattleOutcome.EnemyWin, engine.Outcome);
            Assert.AreEqual(BattlePhase.BattleEnded, engine.Phase);
            Assert.AreEqual(1, engine.ResolvedPairs.Count);
            Assert.IsFalse(engine.CanResolveNextPair);
        }

        [Test]
        public void SimultaneousHopeZero_IsDraw()
        {
            BattleConfig config = new BattleConfig(startingHope: 1, startingFaith: 1);
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                new[] { CardKind.Person, CardKind.Person, CardKind.Person },
                new[] { CardKind.Person, CardKind.Person },
                new[] { CardKind.Person, CardKind.Person, CardKind.Person },
                new[] { CardKind.Person, CardKind.Person },
                config: config);
            engine.StartBattle();
            BattleFixtures.LockIdentity(engine);

            engine.ResolveNextPair();

            Assert.AreEqual(0, engine.Player.Hope);
            Assert.AreEqual(0, engine.Enemy.Hope);
            Assert.AreEqual(BattleOutcome.Draw, engine.Outcome);
            Assert.AreEqual(BattlePhase.BattleEnded, engine.Phase);
        }

        [Test]
        public void RoundEnd_DoesNotApplyExtraFaithLoss_AndNextRoundResetsOrders()
        {
            BattleEngine engine = BattleFixtures.CreateEngine();
            engine.StartBattle();
            BattleFixtures.PlayRound(engine);

            Assert.AreEqual(BattlePhase.RoundEnd, engine.Phase);
            int playerFaith = engine.Player.Faith;
            int enemyFaith = engine.Enemy.Faith;

            engine.BeginNextRound();

            Assert.AreEqual(2, engine.RoundNumber);
            Assert.AreEqual(BattlePhase.OrderChoose, engine.Phase);
            Assert.AreEqual(playerFaith, engine.Player.Faith);
            Assert.AreEqual(enemyFaith, engine.Enemy.Faith);
            Assert.IsFalse(engine.Player.HasLockedOrder);
            Assert.IsFalse(engine.Enemy.HasLockedOrder);
            Assert.AreEqual(3, engine.Player.HandCount);
            Assert.AreEqual(2, engine.Player.UnusedCount);
        }

        [Test]
        public void ForceOutcome_EndsBattleAndBlocksFurtherPairs()
        {
            BattleEngine engine = BattleFixtures.CreateEngine();
            engine.StartBattle();

            Assert.IsTrue(engine.ForceOutcome(BattleOutcome.PlayerWin));
            Assert.AreEqual(BattleOutcome.PlayerWin, engine.Outcome);
            Assert.AreEqual(BattlePhase.BattleEnded, engine.Phase);
            Assert.IsFalse(engine.CanResolveNextPair);
            Assert.IsTrue(engine.Log.Any(e => e.Type == BattleEventType.BattleEnded));
        }

        [Test]
        public void SameSeedAndOrders_AreDeterministic()
        {
            BattleEngine a = BattleFixtures.CreateEngine(777);
            BattleEngine b = BattleFixtures.CreateEngine(777);

            a.StartBattle();
            b.StartBattle();
            BattleFixtures.LockIdentity(a);
            BattleFixtures.LockIdentity(b);
            BattleFixtures.ResolveAll(a);
            BattleFixtures.ResolveAll(b);

            Assert.AreEqual(a.Phase, b.Phase);
            Assert.AreEqual(a.Player.Hope, b.Player.Hope);
            Assert.AreEqual(a.Player.Faith, b.Player.Faith);
            Assert.AreEqual(a.Enemy.Hope, b.Enemy.Hope);
            Assert.AreEqual(a.Enemy.Faith, b.Enemy.Faith);
            Assert.AreEqual(a.ResolvedPairs.Count, b.ResolvedPairs.Count);
            for (int i = 0; i < a.ResolvedPairs.Count; i++)
            {
                Assert.AreEqual(a.ResolvedPairs[i].PlayerCard, b.ResolvedPairs[i].PlayerCard);
                Assert.AreEqual(a.ResolvedPairs[i].EnemyCard, b.ResolvedPairs[i].EnemyCard);
                Assert.AreEqual(a.ResolvedPairs[i].Outcome, b.ResolvedPairs[i].Outcome);
            }
        }

        [Test]
        public void AllEnemyDecks_StartAndResolveAtLeastOneRound()
        {
            string[] enemies =
            {
                "the stupid", "the little", "the lost",
                "the sorrowful", "leader"
            };

            int seed = 500;
            foreach (string enemyId in enemies)
            {
                BattleEnemyDefinition definition = BattleContent.GetEnemyDefinition(enemyId);
                IReadOnlyList<CardKind> playerDeck = definition.HasPlayerDeck
                    ? definition.PlayerDeck
                    : BattleContent.PlayerDeck;

                BattleEngine engine = new BattleEngine(
                    BattleConfig.Default, seed++, playerDeck, definition.Deck,
                    definition.DisplayName, CardCatalog.Default, CardEffectRegistry.Default);

                engine.StartBattle();
                Assert.AreEqual(BattlePhase.OrderChoose, engine.Phase, enemyId);
                Assert.AreEqual(3, engine.Player.HandCount, enemyId);
                Assert.AreEqual(2, engine.Player.UnusedCount, enemyId);

                BattleFixtures.LockIdentity(engine);
                BattleFixtures.ResolveAll(engine);

                Assert.AreNotEqual(BattlePhase.OrderChoose, engine.Phase, enemyId);
                Assert.AreNotEqual(BattlePhase.OrdersRevealed, engine.Phase, enemyId);
                Assert.Greater(engine.ResolvedPairs.Count, 0, enemyId);
            }
        }

        [Test]
        public void LabyrinthInEngine_SwapsThePairOutcome()
        {
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                new[] { CardKind.Cave, CardKind.Person, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Statue },
                new[] { CardKind.Corpse, CardKind.Person, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Statue });
            engine.StartBattle();
            BattleFixtures.LockIdentity(engine);

            PairResolution pair = engine.ResolveNextPair();

            // CORPSE is Buddha-class-targeting; CORPSE forces itself to win,
            // then CAVE swaps the result back to the player.
            Assert.AreEqual(PairOutcome.PlayerWin, pair.Outcome);
            Assert.IsTrue(pair.ForcedWinnerApplied);
            Assert.IsTrue(pair.ResultSwapped);
            Assert.AreEqual(5, engine.Player.Faith);
            Assert.AreEqual(2, engine.Enemy.Faith);
        }

        [Test]
        public void Resolute_CountsAcrossRounds()
        {
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                new[] { CardKind.Resolute, CardKind.Person, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Statue },
                new[] { CardKind.Statue, CardKind.Person, CardKind.Corpse },
                new[] { CardKind.Person, CardKind.Statue });
            engine.StartBattle();
            BattleFixtures.PlayRound(engine);

            Assert.AreEqual(BattlePhase.RoundEnd, engine.Phase);
            engine.BeginNextRound();
            Assert.IsTrue(engine.TryLockOrder(BattleSide.Player, new[] { 0, 1, 2 }));
            Assert.IsTrue(engine.TryLockOrder(BattleSide.Enemy, new[] { 0, 1, 2 }));

            PairResolution secondPlay = engine.ResolveNextPair();
            Assert.AreEqual(3, secondPlay.PlayerStrength);
        }

        [Test]
        public void PeaceInEngine_ReducesBaseLoss()
        {
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                new[] { CardKind.Silence, CardKind.Person, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Statue, CardKind.Corpse },
                new[] { CardKind.Person, CardKind.Statue });
            engine.StartBattle();
            BattleFixtures.LockIdentity(engine);

            PairResolution pair = engine.ResolveNextPair();

            Assert.AreEqual(PairOutcome.EnemyWin, pair.Outcome);
            Assert.AreEqual(1, pair.PlayerFaithLoss); // base 2, reduced by 1
            Assert.AreEqual(4, engine.Player.Faith);
            Assert.AreEqual(5, engine.Enemy.Faith);
        }

        [Test]
        public void AllEnemyProfiles_ChooseValidOrdersAndReveal()
        {
            string[] enemies =
            {
                "the stupid", "the little", "the lost",
                "the sorrowful", "leader"
            };

            int seed = 900;
            foreach (string enemyId in enemies)
            {
                BattleEnemyDefinition definition = BattleContent.GetEnemyDefinition(enemyId);
                IReadOnlyList<CardKind> playerDeck = definition.HasPlayerDeck
                    ? definition.PlayerDeck
                    : BattleContent.PlayerDeck;

                BattleEngine engine = new BattleEngine(
                    BattleConfig.Default, seed++, playerDeck, definition.Deck,
                    definition.DisplayName, CardCatalog.Default, CardEffectRegistry.Default);
                engine.StartBattle();

                IReadOnlyList<int> enemyOrder = BattleAi.ChooseOrder(
                    engine.CreateAiView(BattleSide.Enemy),
                    engine.Config,
                    engine.Cards,
                    engine.Effects,
                    new BattleRng((ulong)seed),
                    definition.AiProfile);

                Assert.IsTrue(BattleOrder.IsValid(enemyOrder, 3), enemyId);
                Assert.IsTrue(engine.TryLockOrder(BattleSide.Enemy, enemyOrder), enemyId);
                Assert.IsTrue(engine.TryLockOrder(BattleSide.Player, new[] { 0, 1, 2 }), enemyId);
                Assert.IsTrue(engine.AreOrdersRevealed, enemyId);

                BattleFixtures.ResolveAll(engine);
                Assert.Greater(engine.ResolvedPairs.Count, 0, enemyId);
            }
        }

        [Test]
        public void AiViewAndOrderContext_ContainBothPublicHands_ButNoOrder()
        {
            BattleEngine engine = BattleFixtures.CreateEngine();
            engine.StartBattle();

            BattleAiView view = engine.CreateAiView(BattleSide.Enemy);
            Assert.AreEqual(3, view.OwnHand.Count);
            Assert.AreEqual(3, view.OpponentHand.Count);
            Assert.AreEqual(engine.Player.Hope, view.OpponentHope);
            Assert.AreEqual(engine.Enemy.Hope, view.OwnHope);

            BattleOrderContext context = engine.CreateOrderContext(BattleSide.Enemy);
            Assert.AreEqual(BattleSide.Enemy, context.Side);
            Assert.AreEqual(3, context.OwnHand.Count);
            Assert.AreEqual(3, context.OpponentHand.Count);
            Assert.AreEqual(5, context.MaxHope);
            Assert.AreEqual(5, context.MaxFaith);
        }
    }
}
