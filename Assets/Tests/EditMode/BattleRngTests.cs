using System.Collections.Generic;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleRngTests
    {
        [Test]
        public void SameSeed_ProducesSameSequence()
        {
            BattleRng a = new BattleRng(12345);
            BattleRng b = new BattleRng(12345);

            for (int i = 0; i < 32; i++)
            {
                Assert.AreEqual(a.NextULong(), b.NextULong(), "Mismatch at index " + i);
            }
        }

        [Test]
        public void DifferentSeeds_ProduceDifferentSequences()
        {
            BattleRng a = new BattleRng(1);
            BattleRng b = new BattleRng(2);

            bool different = false;
            for (int i = 0; i < 16; i++)
            {
                if (a.NextULong() != b.NextULong())
                {
                    different = true;
                    break;
                }
            }

            Assert.IsTrue(different);
        }

        [Test]
        public void Shuffle_IsPermutation()
        {
            List<int> values = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            BattleRng rng = new BattleRng(99);
            rng.Shuffle(values);

            values.Sort();
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7, 8 }, values);
        }

        [Test]
        public void DerivedStreams_AreIndependent()
        {
            BattleRng player = BattleRng.Derive(42, 1);
            BattleRng enemy = BattleRng.Derive(42, 2);

            bool different = false;
            for (int i = 0; i < 16; i++)
            {
                if (player.NextULong() != enemy.NextULong())
                {
                    different = true;
                    break;
                }
            }

            Assert.IsTrue(different);
        }

        [Test]
        public void NextInt_StaysInRange()
        {
            BattleRng rng = new BattleRng(7);
            for (int i = 0; i < 200; i++)
            {
                int value = rng.NextInt(5);
                Assert.GreaterOrEqual(value, 0);
                Assert.Less(value, 5);
            }
        }
    }
}
