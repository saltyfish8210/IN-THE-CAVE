using System.Collections.Generic;
using System.Linq;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class BattleDeterminismTests
    {
        private static BattleEngine CreateEngine(int seed)
        {
            return new BattleEngine(
                BattleConfig.Default,
                seed,
                BattleContent.PlayerDeck,
                BattleContent.GetEnemyDefinition("the stupid").Deck);
        }

        private static string Snapshot(BattleEngine engine)
        {
            return string.Join(",", engine.GetHand(BattleSide.Player).Select(c => (int)c))
                   + "|" + string.Join(",", engine.GetHand(BattleSide.Enemy).Select(c => (int)c))
                   + "|" + engine.Player.Hope + "|" + engine.Player.Faith
                   + "|" + engine.Enemy.Hope + "|" + engine.Enemy.Faith
                   + "|" + engine.Phase;
        }

        private static void ScriptedBattle(BattleEngine engine)
        {
            engine.StartBattle();

            for (int turn = 0; turn < 3 && engine.Phase != BattlePhase.BattleEnded; turn++)
            {
                if (engine.Phase != BattlePhase.TurnChoose) break;

                engine.CommitCard(BattleSide.Player, 0);
                engine.CommitCard(BattleSide.Enemy, 0);
                engine.ResolveTurn();
                engine.Continue();
            }
        }

        [Test]
        public void SameSeed_SameScriptedActions_ProducesIdenticalState()
        {
            BattleEngine a = CreateEngine(777);
            BattleEngine b = CreateEngine(777);

            ScriptedBattle(a);
            ScriptedBattle(b);

            Assert.AreEqual(Snapshot(a), Snapshot(b));
            Assert.AreEqual(a.Outcome, b.Outcome);
            Assert.AreEqual(a.Log.Count, b.Log.Count);

            for (int i = 0; i < a.Log.Count; i++)
            {
                Assert.AreEqual(a.Log[i].Type, b.Log[i].Type, "event type at " + i);
                Assert.AreEqual(a.Log[i].Card, b.Log[i].Card, "event card at " + i);
                Assert.AreEqual(a.Log[i].HopeDelta, b.Log[i].HopeDelta, "event hope at " + i);
                Assert.AreEqual(a.Log[i].FaithDelta, b.Log[i].FaithDelta, "event faith at " + i);
            }
        }

        [Test]
        public void DifferentSeeds_ProduceDifferentDeals()
        {
            BattleEngine baseline = CreateEngine(1);
            baseline.StartBattle();
            List<CardKind> baselineHand = new List<CardKind>(baseline.GetHand(BattleSide.Player));

            bool anyDifferent = false;
            for (int seed = 2; seed <= 8; seed++)
            {
                BattleEngine other = CreateEngine(seed);
                other.StartBattle();
                if (!other.GetHand(BattleSide.Player).SequenceEqual(baselineHand))
                {
                    anyDifferent = true;
                    break;
                }
            }

            Assert.IsTrue(anyDifferent);
        }

    }
}
