using System;
using System.Collections.Generic;
using System.Linq;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleEngineFlowTests
    {
        private const int Seed = 12345;

        private static BattleEngine CreateEngine(
            IEnumerable<CardKind> playerDeck = null,
            IEnumerable<CardKind> enemyDeck = null,
            int seed = Seed)
        {
            return new BattleEngine(
                BattleConfig.Default,
                seed,
                playerDeck ?? BattleContent.PlayerDeck,
                enemyDeck ?? BattleContent.GetEnemyDefinition("the stupid").Deck);
        }

        private static CardKind[] Repeat(CardKind kind, int count)
        {
            CardKind[] cards = new CardKind[count];
            for (int i = 0; i < count; i++) cards[i] = kind;
            return cards;
        }

        private static void PlayTurn(BattleEngine engine)
        {
            Assert.IsTrue(engine.CommitCard(BattleSide.Player, 0));
            Assert.IsTrue(engine.CommitCard(BattleSide.Enemy, 0));
            engine.ResolveTurn();
            engine.Continue();
        }

        [Test]
        public void StartBattle_DealsThreeAndLeavesTwo()
        {
            BattleEngine engine = CreateEngine();
            engine.StartBattle();

            Assert.AreEqual(BattlePhase.TurnChoose, engine.Phase);
            Assert.AreEqual(3, engine.Player.HandCount);
            Assert.AreEqual(2, engine.Player.DrawPileCount);
            Assert.AreEqual(3, engine.Enemy.HandCount);
            Assert.AreEqual(2, engine.Enemy.DrawPileCount);
            Assert.AreEqual(2, engine.Player.Hope);
            Assert.AreEqual(3, engine.Player.Faith);
        }

        [Test]
        public void CommitBoth_EntersTurnReveal()
        {
            BattleEngine engine = CreateEngine();
            engine.StartBattle();
            Assert.IsTrue(engine.CommitCard(BattleSide.Player, 0));
            Assert.AreEqual(BattlePhase.TurnChoose, engine.Phase);

            Assert.IsTrue(engine.CommitCard(BattleSide.Enemy, 0));
            Assert.AreEqual(BattlePhase.TurnReveal, engine.Phase);
        }

        [Test]
        public void ResolveTurn_RequiresBothCommitted()
        {
            BattleEngine engine = CreateEngine();
            engine.StartBattle();
            engine.CommitCard(BattleSide.Player, 0);

            Assert.Throws<InvalidOperationException>(() => engine.ResolveTurn());
        }

        [Test]
        public void ThreeTurns_EndsRound()
        {
            BattleEngine engine = CreateEngine(Repeat(CardKind.Resolute, 5), Repeat(CardKind.Resolute, 5));
            engine.StartBattle();
            PlayTurn(engine);
            PlayTurn(engine);
            PlayTurn(engine);

            Assert.AreEqual(BattlePhase.RoundEnd, engine.Phase);
            Assert.AreEqual(2, engine.Player.Hope);
            Assert.AreEqual(2, engine.Enemy.Hope);
            Assert.AreEqual(2, engine.Player.Faith);
            Assert.AreEqual(2, engine.Enemy.Faith);
            Assert.IsTrue(engine.Log.Any(e => e.Type == BattleEventType.RoundEndFaithLoss));
        }

        [Test]
        public void RoundEnd_FaithLossCanEndBattle()
        {
            BattleEngine engine = CreateEngine(Repeat(CardKind.Resolute, 5), Repeat(CardKind.Resolute, 5));
            engine.StartBattle();
            PlayTurn(engine);
            PlayTurn(engine);

            engine.GetSideState(BattleSide.Enemy).Hope = 0;
            engine.GetSideState(BattleSide.Enemy).Faith = 1;

            engine.CommitCard(BattleSide.Player, 0);
            engine.CommitCard(BattleSide.Enemy, 0);
            engine.ResolveTurn();
            Assert.AreEqual(BattleOutcome.None, engine.Outcome);

            engine.Continue();

            Assert.AreEqual(BattlePhase.BattleEnded, engine.Phase);
            Assert.AreEqual(BattleOutcome.PlayerWin, engine.Outcome);
            Assert.AreEqual(0, engine.Enemy.Hope);
            Assert.AreEqual(0, engine.Enemy.Faith);
        }

        [Test]
        public void BeginNextRound_Reshuffles_AndPreservesResources()
        {
            // 玩家每回合打出 Corpse，自损 1 FAITH；敌人 Statue 无效果。
            BattleEngine engine = CreateEngine(Repeat(CardKind.Corpse, 5), Repeat(CardKind.Statue, 5));
            engine.StartBattle();
            PlayTurn(engine);
            PlayTurn(engine);
            PlayTurn(engine);

            Assert.AreEqual(BattlePhase.RoundEnd, engine.Phase);
            Assert.AreEqual(1, engine.Player.Hope);
            Assert.AreEqual(2, engine.Player.Faith);

            engine.BeginNextRound();

            Assert.AreEqual(BattlePhase.TurnChoose, engine.Phase);
            Assert.AreEqual(2, engine.RoundNumber);
            Assert.AreEqual(1, engine.Player.Hope);
            Assert.AreEqual(2, engine.Player.Faith);
            Assert.AreEqual(3, engine.Player.HandCount);
            Assert.AreEqual(3, engine.Enemy.HandCount);
        }

        [Test]
        public void ForceOutcome_PlayerWin_EndsBattleImmediately()
        {
            BattleEngine engine = CreateEngine();
            engine.StartBattle();

            Assert.IsTrue(engine.ForceOutcome(BattleOutcome.PlayerWin));
            Assert.AreEqual(BattlePhase.BattleEnded, engine.Phase);
            Assert.AreEqual(BattleOutcome.PlayerWin, engine.Outcome);
            Assert.IsTrue(engine.Log.Any(e => e.Type == BattleEventType.BattleEnded));

            // 已经结束，不能再次强制结果。
            Assert.IsFalse(engine.ForceOutcome(BattleOutcome.PlayerWin));
        }

        [Test]
        public void InvalidAction_BeforeStartOrDoubleCommit_IsRejected()
        {
            BattleEngine engine = CreateEngine();

            Assert.IsFalse(engine.CommitCard(BattleSide.Player, 0));

            engine.StartBattle();
            Assert.IsTrue(engine.CommitCard(BattleSide.Player, 0));
            Assert.IsFalse(engine.CommitCard(BattleSide.Player, 0));
        }

        [Test]
        public void CommitCard_RemovesCardFromHand()
        {
            BattleEngine engine = CreateEngine();
            engine.StartBattle();
            CardKind expected = engine.GetHand(BattleSide.Player)[1];
            engine.CommitCard(BattleSide.Player, 1);

            Assert.AreEqual(expected, engine.Player.PendingCard);
            Assert.AreEqual(2, engine.Player.HandCount);
        }

        [Test]
        public void Log_ContainsBattleAndRoundEvents()
        {
            BattleEngine engine = CreateEngine();
            engine.StartBattle();

            Assert.IsTrue(engine.Log.Any(e => e.Type == BattleEventType.BattleStarted));
            Assert.IsTrue(engine.Log.Any(e => e.Type == BattleEventType.RoundStarted));
            Assert.IsTrue(engine.Log.Any(e => e.Type == BattleEventType.HandDealt));
        }

        [Test]
        public void ChildVsPerson_NoEffect()
        {
            BattleEngine engine = CreateEngine(Repeat(CardKind.Child, 5), Repeat(CardKind.Person, 5));
            engine.StartBattle();
            engine.CommitCard(BattleSide.Player, 0);
            engine.CommitCard(BattleSide.Enemy, 0);
            TurnResult result = engine.ResolveTurn();

            Assert.AreEqual(CardKind.Child, result.PlayerCard);
            Assert.AreEqual(CardKind.Person, result.EnemyCard);
            Assert.AreEqual(3, engine.Player.Faith);
            Assert.AreEqual(3, engine.Enemy.Faith);
            Assert.AreEqual(0, engine.Player.Discard.Count);
            Assert.AreEqual(0, engine.Enemy.Discard.Count);
            Assert.IsFalse(engine.Log.Any(e => e.Type == BattleEventType.CardInteraction));
        }

        [Test]
        public void ChildVsStatue_GainsFaith()
        {
            BattleEngine engine = CreateEngine(Repeat(CardKind.Child, 5), Repeat(CardKind.Statue, 5));
            engine.StartBattle();
            engine.CommitCard(BattleSide.Player, 0);
            engine.CommitCard(BattleSide.Enemy, 0);
            TurnResult result = engine.ResolveTurn();

            Assert.AreEqual(CardKind.Child, result.PlayerCard);
            Assert.AreEqual(CardKind.Statue, result.EnemyCard);
            // FAITH 已满时 +1 溢出：HOPE +1、FAITH 从 0 开始。
            Assert.AreEqual(0, engine.Player.Faith);
            Assert.AreEqual(3, engine.Player.Hope);
            Assert.AreEqual(0, engine.Enemy.Discard.Count);
            Assert.AreEqual(2, engine.Enemy.DrawPileCount);
        }

        [Test]
        public void BothPlayChild_NoReplacementNoEffect()
        {
            BattleEngine engine = CreateEngine(Repeat(CardKind.Child, 5), Repeat(CardKind.Child, 5));
            engine.StartBattle();
            engine.CommitCard(BattleSide.Player, 0);
            engine.CommitCard(BattleSide.Enemy, 0);
            TurnResult result = engine.ResolveTurn();

            Assert.AreEqual(CardKind.Child, result.PlayerCard);
            Assert.AreEqual(CardKind.Child, result.EnemyCard);
            Assert.AreEqual(0, engine.Player.Discard.Count);
            Assert.AreEqual(0, engine.Enemy.Discard.Count);
            Assert.AreEqual(2, engine.Player.DrawPileCount);
            Assert.AreEqual(2, engine.Enemy.DrawPileCount);
            Assert.AreEqual(3, engine.Player.Faith);
            Assert.AreEqual(3, engine.Enemy.Faith);
            Assert.IsFalse(engine.Log.Any(e => e.Type == BattleEventType.CardInteraction));
        }

        [Test]
        public void RoundEndLog_UsesEnemyNameAndCaps()
        {
            BattleEngine engine = new BattleEngine(
                BattleConfig.Default,
                Seed,
                Repeat(CardKind.Resolute, 5),
                Repeat(CardKind.Resolute, 5),
                "The Sorrowful");

            engine.StartBattle();
            PlayTurn(engine);
            PlayTurn(engine);
            PlayTurn(engine);

            int roundEndIndex = -1;
            for (int i = 0; i < engine.Log.Count; i++)
            {
                if (engine.Log[i].Type == BattleEventType.RoundEndFaithLoss)
                {
                    roundEndIndex = i;
                    break;
                }
            }
            Assert.GreaterOrEqual(roundEndIndex, 0);

            // 每局结束 FAITH-1 的资源行也必须使用敌人名字和上限。
            bool sawPlayer = false;
            bool sawEnemy = false;
            for (int i = roundEndIndex + 1; i < engine.Log.Count; i++)
            {
                BattleEvent battleEvent = engine.Log[i];
                if (battleEvent.Type != BattleEventType.ResourceChanged) continue;

                if (battleEvent.Message.Contains("You: HOPE 2/3 / FAITH 2/3")) sawPlayer = true;
                if (battleEvent.Message.Contains("The Sorrowful: HOPE 2/3 / FAITH 2/3")) sawEnemy = true;
            }

            Assert.IsTrue(sawPlayer);
            Assert.IsTrue(sawEnemy);
        }

        [Test]
        public void PersonVsPerson_LogsRuleOnce()
        {
            BattleEngine engine = CreateEngine(Repeat(CardKind.Person, 5), Repeat(CardKind.Person, 5));
            engine.StartBattle();
            engine.CommitCard(BattleSide.Player, 0);
            engine.CommitCard(BattleSide.Enemy, 0);
            engine.ResolveTurn();

            int ruleLines = engine.Log.Count(e => e.Type == BattleEventType.RuleApplied
                && e.RuleId == BattleRuleIds.PersonVsPersonBase);
            Assert.AreEqual(1, ruleLines);
        }

        [Test]
        public void Log_UsesEnemyNameAndShowsResourceCaps()
        {
            BattleEngine engine = new BattleEngine(
                BattleConfig.Default,
                Seed,
                Repeat(CardKind.Person, 5),
                Repeat(CardKind.Statue, 5),
                "The Lost");

            engine.StartBattle();
            engine.CommitCard(BattleSide.Player, 0);
            engine.CommitCard(BattleSide.Enemy, 0);
            engine.ResolveTurn();

            // 凡人 vs 佛像：玩家 FAITH 从 3 溢出，HOPE +1、FAITH 从 0 开始。
            Assert.IsTrue(engine.Log.Any(e => e.Type == BattleEventType.ResourceChanged
                && e.Message.Contains("You: HOPE 3/3 / FAITH 0/3")));
            Assert.IsTrue(engine.Log.Any(e => e.Type == BattleEventType.ResourceChanged
                && e.Message.Contains("The Lost: HOPE 2/3 / FAITH 3/3")));
            Assert.IsFalse(engine.Log.Any(e => e.Type == BattleEventType.ResourceChanged
                && e.Message.Contains("Enemy:")));
        }

        [Test]
        public void OverflowAndDepletionLogs_UseEnemyPossessiveName()
        {
            BattleEngine engine = new BattleEngine(
                BattleConfig.Default,
                Seed,
                Repeat(CardKind.Silence, 5),
                Repeat(CardKind.Corpse, 5),
                "The Lost");

            engine.StartBattle();
            engine.CommitCard(BattleSide.Player, 0);
            engine.CommitCard(BattleSide.Enemy, 0);
            engine.ResolveTurn();

            // 尸体自损 -1，再叠加安宁 vs 尸体的 +2：3 → 2 → 4，溢出。
            Assert.IsTrue(engine.Log.Any(e => e.Message != null
                && e.Message.Contains("The Lost's FAITH overflowed")));
        }

        [Test]
        public void ChildVsCorpse_ChildLosesHopeCorpseLosesFaith()
        {
            BattleEngine engine = CreateEngine(Repeat(CardKind.Child, 5), Repeat(CardKind.Corpse, 5));
            engine.StartBattle();
            engine.CommitCard(BattleSide.Player, 0);
            engine.CommitCard(BattleSide.Enemy, 0);
            TurnResult result = engine.ResolveTurn();

            // 尸体自损 -1 FAITH，组合再让尸体方 -1 FAITH；孩子方 HOPE-1。
            Assert.AreEqual(CardKind.Child, result.PlayerCard);
            Assert.AreEqual(CardKind.Corpse, result.EnemyCard);
            Assert.AreEqual(1, engine.Player.Hope);
            Assert.AreEqual(3, engine.Player.Faith);
            Assert.AreEqual(2, engine.Enemy.Hope);
            Assert.AreEqual(1, engine.Enemy.Faith);
            Assert.AreEqual(0, engine.Player.Discard.Count);
            Assert.AreEqual(0, engine.Enemy.Discard.Count);
            Assert.IsFalse(engine.Log.Any(e => e.Type == BattleEventType.CardInteraction));
        }
    }
}
