using System.Linq;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleEngineCommitTests
    {
        private static BattleEngine CreateTurnChooseEngine()
        {
            BattleEngine engine = new BattleEngine(
                BattleConfig.Default,
                12345,
                BattleContent.PlayerDeck,
                BattleContent.GetEnemyDefinition("the stupid").Deck);
            engine.StartBattle();
            return engine;
        }

        [Test]
        public void CanCommitCard_RejectsInvalidIndexAndWrongPhase()
        {
            BattleEngine engine = CreateTurnChooseEngine();

            Assert.IsTrue(engine.CanCommitCard(BattleSide.Player, 0));
            Assert.IsFalse(engine.CanCommitCard(BattleSide.Player, -1));
            Assert.IsFalse(engine.CanCommitCard(BattleSide.Player, 99));
        }

        [Test]
        public void TryCommitBoth_IsAtomicOnInvalidIndex()
        {
            BattleEngine engine = CreateTurnChooseEngine();

            Assert.IsFalse(engine.TryCommitBoth(-1, 0));
            Assert.IsNull(engine.Player.PendingCard);
            Assert.IsNull(engine.Enemy.PendingCard);
            Assert.AreEqual(BattlePhase.TurnChoose, engine.Phase);
        }

        [Test]
        public void TryCommitBoth_CommitsPlayerThenEnemy()
        {
            BattleEngine engine = CreateTurnChooseEngine();

            Assert.IsTrue(engine.TryCommitBoth(0, 0));
            Assert.AreEqual(BattlePhase.TurnReveal, engine.Phase);

            var committed = engine.Log
                .Where(e => e.Type == BattleEventType.CardCommitted)
                .ToList();

            Assert.AreEqual(2, committed.Count);
            Assert.AreEqual(BattleSide.Player, committed[0].Side);
            Assert.AreEqual(BattleSide.Enemy, committed[1].Side);
        }

        [Test]
        public void TryCommitBoth_RejectsWhenAlreadyCommitted()
        {
            BattleEngine engine = CreateTurnChooseEngine();
            Assert.IsTrue(engine.TryCommitBoth(0, 0));

            Assert.IsFalse(engine.TryCommitBoth(1, 1));
        }
    }
}
