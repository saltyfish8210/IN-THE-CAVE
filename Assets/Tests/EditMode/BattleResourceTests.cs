using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleResourceTests
    {
        private static readonly BattleConfig Config = BattleConfig.Default;

        private static ResourceChange Apply(int hope, int faith, int hopeDelta, int faithDelta)
        {
            return BattleResourceRules.Apply(hope, faith, hopeDelta, faithDelta, Config);
        }

        [Test]
        public void FaithLoss_Normal()
        {
            ResourceChange change = Apply(3, 3, 0, -1);

            Assert.AreEqual(3, change.Hope);
            Assert.AreEqual(2, change.Faith);
            Assert.IsFalse(change.FaithDepleted);
            Assert.IsFalse(change.FaithDepletionPaid);
        }

        [Test]
        public void FaithLoss_FromOneToZero_ConsumesOneHopeAndRefills()
        {
            ResourceChange change = Apply(3, 1, 0, -1);

            Assert.AreEqual(2, change.Hope);
            Assert.AreEqual(3, change.Faith);
            Assert.IsTrue(change.FaithDepleted);
            Assert.IsTrue(change.FaithDepletionPaid);
        }

        [Test]
        public void FaithLoss_FromOneByTwo_ConsumesExactlyOneHope()
        {
            ResourceChange change = Apply(3, 1, 0, -2);

            Assert.AreEqual(2, change.Hope);
            Assert.AreEqual(3, change.Faith);
            Assert.IsTrue(change.FaithDepleted);
            Assert.IsTrue(change.FaithDepletionPaid);
        }

        [Test]
        public void FaithLoss_WhenHopeAlreadyZero_LeavesBothZero()
        {
            ResourceChange change = Apply(0, 1, 0, -1);

            Assert.AreEqual(0, change.Hope);
            Assert.AreEqual(0, change.Faith);
            Assert.IsTrue(change.FaithDepleted);
            Assert.IsFalse(change.FaithDepletionPaid);
        }

        [Test]
        public void FaithGain_AtMax_RollsOverFromZero()
        {
            ResourceChange change = Apply(2, 3, 0, 1);

            Assert.AreEqual(3, change.Hope);
            Assert.AreEqual(0, change.Faith);
            Assert.IsTrue(change.FaithOverflowed);
        }

        [Test]
        public void FaithGain_AtMaxAndMaxHope_RollsOverFromZero()
        {
            ResourceChange change = Apply(3, 3, 0, 1);

            Assert.AreEqual(3, change.Hope);
            Assert.AreEqual(0, change.Faith);
            Assert.IsTrue(change.FaithOverflowed);
        }

        [Test]
        public void FaithGain_AtTwoPlusTwo_RollsOverFromZero()
        {
            ResourceChange change = Apply(2, 2, 0, 2);

            Assert.AreEqual(3, change.Hope);
            Assert.AreEqual(0, change.Faith);
            Assert.IsTrue(change.FaithOverflowed);
        }

        [Test]
        public void FaithGain_OverflowByTwo_KeepsRemainderAfterZero()
        {
            // FAITH 3 + 2 = 5：第一点溢出换 1 HOPE，剩下 1 点从 0 开始累计。
            ResourceChange change = Apply(1, 3, 0, 2);

            Assert.AreEqual(2, change.Hope);
            Assert.AreEqual(1, change.Faith);
            Assert.IsTrue(change.FaithOverflowed);
        }

        [Test]
        public void FaithGain_AtOnePlusTwo_ReachesCapWithoutHopeGain()
        {
            ResourceChange change = Apply(1, 1, 0, 2);

            Assert.AreEqual(1, change.Hope);
            Assert.AreEqual(3, change.Faith);
            Assert.IsFalse(change.FaithOverflowed);
        }

        [Test]
        public void HopeGain_IsCappedAtMax()
        {
            ResourceChange change = Apply(3, 2, 1, 0);

            Assert.AreEqual(3, change.Hope);
        }

        [Test]
        public void HopeLoss_IsClampedAtZero()
        {
            ResourceChange change = Apply(0, 3, -1, 0);

            Assert.AreEqual(0, change.Hope);
        }

        [Test]
        public void CombinedHopeAndFaithLoss_AppliesBoth()
        {
            ResourceChange change = Apply(3, 3, -1, -1);

            Assert.AreEqual(2, change.Hope);
            Assert.AreEqual(2, change.Faith);
        }
    }
}
