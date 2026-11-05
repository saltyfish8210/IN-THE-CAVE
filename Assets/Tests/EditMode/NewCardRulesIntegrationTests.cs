using System.Linq;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    /// <summary>新牌规则走完整 Engine 管线的集成验证（规则方向、叠加、资源归一化）。</summary>
    public class NewCardRulesIntegrationTests
    {
        [Test]
        public void HeadlessBuddhaVsPerson_ReducesFaithByOne()
        {
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                new[] { CardKind.HeadlessBuddha, CardKind.Statue, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Person },
                new[] { CardKind.Person, CardKind.Statue, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Person });

            engine.StartBattle();
            Assert.IsTrue(engine.CommitCard(BattleSide.Player, 0));
            Assert.IsTrue(engine.CommitCard(BattleSide.Enemy, 0));
            engine.ResolveTurn();

            Assert.AreEqual(2, engine.Player.Hope);
            Assert.AreEqual(3, engine.Player.Faith);
            Assert.AreEqual(2, engine.Enemy.Hope);
            Assert.AreEqual(2, engine.Enemy.Faith);
            Assert.IsTrue(engine.Log.Any(e => e.RuleId == BattleRuleIds.HeadlessBuddhaVsPersonFaithLoss));
        }

        [Test]
        public void SilenceVsCorpse_StacksWithCorpseSolo_AndOverflowsIntoHope()
        {
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                new[] { CardKind.Silence, CardKind.Statue, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Person },
                new[] { CardKind.Corpse, CardKind.Person, CardKind.Person },
                new[] { CardKind.Statue, CardKind.Statue });

            engine.StartBattle();
            Assert.IsTrue(engine.CommitCard(BattleSide.Player, 0));
            Assert.IsTrue(engine.CommitCard(BattleSide.Enemy, 0));
            engine.ResolveTurn();

            // 尸体自损 -1，沉默 vs 尸体 +2 => 净 +1 FAITH；满 3 后溢出：
            // HOPE +1、FAITH 从 0 开始。
            Assert.AreEqual(2, engine.Player.Hope);
            Assert.AreEqual(3, engine.Player.Faith);
            Assert.AreEqual(3, engine.Enemy.Hope);
            Assert.AreEqual(0, engine.Enemy.Faith);
            Assert.IsTrue(engine.Log.Any(e => e.RuleId == BattleRuleIds.CorpseSoloFaithLoss));
            Assert.IsTrue(engine.Log.Any(e => e.RuleId == BattleRuleIds.SilenceVsCorpseGain));
        }

        [Test]
        public void SilenceVsPerson_GainsTwoFaith()
        {
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                new[] { CardKind.Silence, CardKind.Statue, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Person },
                new[] { CardKind.Person, CardKind.Statue, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Person });

            engine.StartBattle();
            Assert.IsTrue(engine.CommitCard(BattleSide.Player, 0));
            Assert.IsTrue(engine.CommitCard(BattleSide.Enemy, 0));
            engine.ResolveTurn();

            // 凡人没有单独效果；安宁 vs 凡人 +2 FAITH：3 + 2 溢出，
            // HOPE +1，剩余 1 点 FAITH 从 0 开始累计。
            Assert.AreEqual(2, engine.Player.Hope);
            Assert.AreEqual(3, engine.Player.Faith);
            Assert.AreEqual(3, engine.Enemy.Hope);
            Assert.AreEqual(1, engine.Enemy.Faith);
            Assert.IsTrue(engine.Log.Any(e => e.RuleId == BattleRuleIds.SilenceVsPersonGain));
        }

        [Test]
        public void GiantBuddha_AtFullFaith_OverflowsIntoHope()
        {
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                new[] { CardKind.GiantBuddha, CardKind.Statue, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Person },
                BattleFixtures.Repeat(CardKind.Statue, 3),
                BattleFixtures.Repeat(CardKind.Person, 2));

            engine.StartBattle();
            Assert.IsTrue(engine.CommitCard(BattleSide.Player, 0));
            Assert.IsTrue(engine.CommitCard(BattleSide.Enemy, 0));
            engine.ResolveTurn();

            // 巨佛：自己 +1 FAITH；FAITH 已满，溢出为 +1 HOPE，FAITH 从 0 开始。
            // 对方佛像没有单独效果。
            Assert.AreEqual(3, engine.Player.Hope);
            Assert.AreEqual(0, engine.Player.Faith);
            Assert.AreEqual(2, engine.Enemy.Hope);
            Assert.AreEqual(3, engine.Enemy.Faith);
        }

        [Test]
        public void ResoluteVsStatue_ReducesStatueFaithByOne()
        {
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                new[] { CardKind.Resolute, CardKind.Person, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Statue },
                new[] { CardKind.Statue, CardKind.Person, CardKind.Person },
                new[] { CardKind.Person, CardKind.Statue });

            engine.StartBattle();
            Assert.IsTrue(engine.CommitCard(BattleSide.Player, 0));
            Assert.IsTrue(engine.CommitCard(BattleSide.Enemy, 0));
            engine.ResolveTurn();

            // 佛像没有单独效果；坚定让佛像方 -1 FAITH（3 -> 2）。
            Assert.AreEqual(2, engine.Player.Hope);
            Assert.AreEqual(3, engine.Player.Faith);
            Assert.AreEqual(2, engine.Enemy.Hope);
            Assert.AreEqual(2, engine.Enemy.Faith);
            Assert.IsTrue(engine.Log.Any(e => e.RuleId == BattleRuleIds.ResoluteVsStatueFaithLoss));
        }

        [Test]
        public void ResoluteVsGiantBuddha_ReducesFaithByTwo()
        {
            BattleEngine engine = BattleFixtures.CreateEngineWithDeal(
                new[] { CardKind.Resolute, CardKind.Person, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Statue },
                new[] { CardKind.GiantBuddha, CardKind.Person, CardKind.Statue },
                new[] { CardKind.Person, CardKind.Statue });

            engine.StartBattle();
            Assert.IsTrue(engine.CommitCard(BattleSide.Player, 0));
            Assert.IsTrue(engine.CommitCard(BattleSide.Enemy, 0));
            engine.ResolveTurn();

            // 单独效果先结算：巨佛自己 +1，FAITH 满，溢出 +1 HOPE、FAITH 归 0。
            // 组合效果后结算：坚定让巨佛方 -2 FAITH；FAITH 归零后消耗 1 HOPE 回满。
            Assert.AreEqual(2, engine.Player.Hope);
            Assert.AreEqual(3, engine.Player.Faith);
            Assert.AreEqual(2, engine.Enemy.Hope);
            Assert.AreEqual(3, engine.Enemy.Faith);
            Assert.IsTrue(engine.Log.Any(e => e.RuleId == BattleRuleIds.ResoluteVsGiantBuddhaFaithLoss));
        }
    }
}
