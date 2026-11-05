using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleStoryResultPolicyTests
    {
        [TestCase(BattleOutcome.PlayerWin, true, true, false)]
        [TestCase(BattleOutcome.EnemyWin, true, false, true)]
        [TestCase(BattleOutcome.Draw, true, false, true)]
        [TestCase(BattleOutcome.None, false, false, false)]
        public void Resolve_MapsOutcomeToStoryFlags(
            BattleOutcome outcome,
            bool expectedWrite,
            bool expectedWon,
            bool expectedLostOnce)
        {
            StoryBattleResult result = BattleStoryResultPolicy.Resolve(outcome);

            Assert.AreEqual(expectedWrite, result.WriteFlags);
            Assert.AreEqual(expectedWon, result.Won);
            Assert.AreEqual(expectedLostOnce, result.LostOnce);
        }
    }
}
