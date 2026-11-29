using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleResourceTests
    {
        [Test]
        public void NormalLoss_OnlyReducesFaith()
        {
            ResourceChange change = BattleResourceRules.Apply(
                3, 3, 0, -1, BattleConfig.Default);

            Assert.AreEqual(3, change.Hope);
            Assert.AreEqual(2, change.Faith);
            Assert.IsFalse(change.FaithDepleted);
        }

        [Test]
        public void FaithDepletion_ConsumesHopeAndRefills()
        {
            ResourceChange change = BattleResourceRules.Apply(
                3, 1, 0, -2, BattleConfig.Default);

            Assert.AreEqual(2, change.Hope);
            Assert.AreEqual(5, change.Faith);
            Assert.IsTrue(change.FaithDepleted);
            Assert.IsTrue(change.FaithDepletionPaid);
        }

        [Test]
        public void FaithDepletionAtHopeOne_KillsTheSide()
        {
            ResourceChange change = BattleResourceRules.Apply(
                1, 1, 0, -2, BattleConfig.Default);

            Assert.AreEqual(0, change.Hope);
            Assert.AreEqual(5, change.Faith);
            Assert.IsTrue(change.FaithDepleted);
            Assert.IsTrue(change.FaithDepletionPaid);
        }

        [Test]
        public void FaithDepletionAtHopeZero_ZeroesBoth()
        {
            ResourceChange change = BattleResourceRules.Apply(
                0, 1, 0, -2, BattleConfig.Default);

            Assert.AreEqual(0, change.Hope);
            Assert.AreEqual(0, change.Faith);
            Assert.IsTrue(change.FaithDepleted);
            Assert.IsFalse(change.FaithDepletionPaid);
        }

        [Test]
        public void PositiveFaith_ClampsWithoutHopeOverflow()
        {
            ResourceChange change = BattleResourceRules.Apply(
                2, 5, 0, 3, BattleConfig.Default);

            Assert.AreEqual(2, change.Hope);
            Assert.AreEqual(5, change.Faith);
            Assert.IsFalse(change.FaithDepleted);
        }

        [Test]
        public void Hope_ClampsAtBounds()
        {
            Assert.AreEqual(0, BattleResourceRules.Apply(
                0, 5, -1, 0, BattleConfig.Default).Hope);
            Assert.AreEqual(5, BattleResourceRules.Apply(
                5, 3, 2, 0, BattleConfig.Default).Hope);
        }

        [Test]
        public void Config_DefaultsMatchTheRedesign()
        {
            BattleConfig config = BattleConfig.Default;

            Assert.AreEqual(5, config.MaxHope);
            Assert.AreEqual(5, config.MaxFaith);
            Assert.AreEqual(5, config.StartingHope);
            Assert.AreEqual(5, config.StartingFaith);
            Assert.AreEqual(3, config.HandSize);
            Assert.AreEqual(5, config.DeckSize);
            Assert.AreEqual(2, config.PairLoserFaithLoss);
            Assert.AreEqual(1, config.PairTieFaithLoss);
            Assert.AreEqual(3, config.PairsPerRound);
        }
    }
}
