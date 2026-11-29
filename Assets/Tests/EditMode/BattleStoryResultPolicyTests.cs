using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleStoryResultPolicyTests
    {
        [TestCase(BattleOutcome.PlayerWin, true, false)]
        [TestCase(BattleOutcome.EnemyWin, false, true)]
        [TestCase(BattleOutcome.Draw, false, true)]
        [TestCase(BattleOutcome.None, false, false)]
        public void PassesAndFails_OnlyPlayerWinPasses(
            BattleOutcome outcome, bool passes, bool fails)
        {
            Assert.AreEqual(passes, BattleStoryResultPolicy.Passes(outcome));
            Assert.AreEqual(fails, BattleStoryResultPolicy.Fails(outcome));
        }

        [TestCase(BattleOutcome.PlayerWin, true, true, false)]
        [TestCase(BattleOutcome.EnemyWin, true, false, true)]
        [TestCase(BattleOutcome.Draw, true, false, true)]
        [TestCase(BattleOutcome.None, false, false, false)]
        public void Resolve_MapsOutcomeToStoryFlags(
            BattleOutcome outcome, bool writeFlags, bool won, bool lostOnce)
        {
            StoryBattleResult result = BattleStoryResultPolicy.Resolve(outcome);

            Assert.AreEqual(writeFlags, result.WriteFlags);
            Assert.AreEqual(won, result.Won);
            Assert.AreEqual(lostOnce, result.LostOnce);
        }
    }
}
