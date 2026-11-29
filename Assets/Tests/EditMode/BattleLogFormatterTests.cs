using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleLogFormatterTests
    {
        [Test]
        public void RoundStarted_FormatsHeader()
        {
            Assert.AreEqual("--- ROUND 2 ---", BattleLogFormatter.Format(
                new BattleEvent(BattleEventType.RoundStarted, round: 2)));
        }

        [Test]
        public void HandsDealt_PassesMessage()
        {
            Assert.AreEqual("Hands revealed", BattleLogFormatter.Format(
                new BattleEvent(BattleEventType.HandsDealt, message: "Hands revealed")));
        }

        [Test]
        public void PairResolved_PassesMessage()
        {
            string message = "PAIR 1 — tie";
            Assert.AreEqual(message, BattleLogFormatter.Format(
                new BattleEvent(BattleEventType.PairResolved, message: message)));
        }

        [Test]
        public void ResourceAndDepletion_PassMessages()
        {
            Assert.AreEqual("You: HOPE 5/5", BattleLogFormatter.Format(
                new BattleEvent(BattleEventType.ResourceChanged, message: "You: HOPE 5/5")));
            Assert.AreEqual("Faith depleted", BattleLogFormatter.Format(
                new BattleEvent(BattleEventType.FaithDepleted, message: "Faith depleted")));
        }

        [Test]
        public void RoundEnded_FormatsRound()
        {
            Assert.AreEqual("Round 1 complete.", BattleLogFormatter.Format(
                new BattleEvent(BattleEventType.RoundEnded, round: 1)));
        }

        [Test]
        public void BattleEnded_FormatsOutcome()
        {
            Assert.AreEqual("Battle ended: YOU WIN.", BattleLogFormatter.Format(
                new BattleEvent(BattleEventType.BattleEnded, outcome: BattleOutcome.PlayerWin)));
        }

        [Test]
        public void BattleStarted_HasNoLogLine()
        {
            Assert.IsNull(BattleLogFormatter.Format(
                new BattleEvent(BattleEventType.BattleStarted)));
        }

        [Test]
        public void KindName_UsesCatalog()
        {
            Assert.AreEqual("MORTAL", BattleLogFormatter.KindName(CardKind.Person));
            Assert.AreEqual("???", BattleLogFormatter.KindName((CardKind?)null));
        }
    }
}
