using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleLogFormatterTests
    {
        [Test]
        public void RuleApplied_UsesRuleCatalogText()
        {
            BattleEvent battleEvent = new BattleEvent(
                BattleEventType.RuleApplied,
                ruleId: BattleRuleIds.PersonVsStatueGain);

            Assert.AreEqual("MORTAL vs STATUE — the MORTAL side gains 1 FAITH.", BattleLogFormatter.Format(battleEvent));
        }

        [Test]
        public void RoundEndFaithLoss_PassesThroughMessage()
        {
            BattleEvent battleEvent = new BattleEvent(
                BattleEventType.RoundEndFaithLoss,
                message: "Round 1 ended — both sides lose 1 FAITH.");

            Assert.AreEqual(
                "Round 1 ended — both sides lose 1 FAITH.",
                BattleLogFormatter.Format(battleEvent));
        }

        [Test]
        public void BattleEnded_FormatsOutcome()
        {
            BattleEvent battleEvent = new BattleEvent(
                BattleEventType.BattleEnded,
                outcome: BattleOutcome.PlayerWin);

            Assert.AreEqual("Battle ended: YOU WIN.", BattleLogFormatter.Format(battleEvent));
        }

        [Test]
        public void CardInteraction_PassesThroughMessage()
        {
            BattleEvent battleEvent = new BattleEvent(
                BattleEventType.CardInteraction,
                message: "CHILD — Enemy discards MORTAL and draws STATUE.");

            Assert.AreEqual(
                "CHILD — Enemy discards MORTAL and draws STATUE.",
                BattleLogFormatter.Format(battleEvent));
        }

        [Test]
        public void KindName_NullIsQuestionMarks()
        {
            Assert.AreEqual("???", BattleLogFormatter.KindName(null));
        }
    }
}
