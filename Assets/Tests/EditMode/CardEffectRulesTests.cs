using System.Collections.Generic;
using System.Linq;
using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    /// <summary>规则表测试直接跑 CardEffectCatalog，确保生产路径和测试路径是同一份规则。</summary>
    public class CardEffectRulesTests
    {
        [TestCase(CardKind.Person, CardKind.Person, 2, 2, 0, -1, 0, -1)]
        [TestCase(CardKind.Person, CardKind.Person, 3, 1, 0, -1, 0, -1)]
        [TestCase(CardKind.Person, CardKind.Person, 1, 3, 0, -1, 0, -1)]
        [TestCase(CardKind.Person, CardKind.Statue, 2, 2, 0, 1, 0, 0)]
        [TestCase(CardKind.Statue, CardKind.Person, 2, 2, 0, 0, 0, 1)]
        [TestCase(CardKind.Person, CardKind.Corpse, 2, 2, -1, 0, 0, -1)]
        [TestCase(CardKind.Corpse, CardKind.Person, 2, 2, 0, -1, -1, 0)]
        [TestCase(CardKind.Person, CardKind.Fool, 2, 2, 0, 1, 0, 0)]
        [TestCase(CardKind.Fool, CardKind.Person, 2, 2, 0, 0, 0, 1)]
        [TestCase(CardKind.Statue, CardKind.Statue, 2, 2, 0, 0, 0, 0)]
        [TestCase(CardKind.Statue, CardKind.Corpse, 2, 2, 0, 0, 0, -1)]
        [TestCase(CardKind.Corpse, CardKind.Statue, 2, 2, 0, -1, 0, 0)]
        [TestCase(CardKind.Corpse, CardKind.Corpse, 2, 2, 0, -1, 0, -1)]
        [TestCase(CardKind.Corpse, CardKind.Fool, 2, 2, 0, 0, 0, 0)]
        [TestCase(CardKind.Fool, CardKind.Corpse, 2, 2, 0, 0, 0, 0)]
        [TestCase(CardKind.Fool, CardKind.Fool, 2, 2, 0, 1, 0, 1)]
        [TestCase(CardKind.Statue, CardKind.Fool, 2, 2, 0, 1, 0, 0)]
        [TestCase(CardKind.Fool, CardKind.Statue, 2, 2, 0, 0, 0, 1)]
        [TestCase(CardKind.Child, CardKind.Statue, 2, 2, 0, 1, 0, 0)]
        [TestCase(CardKind.Statue, CardKind.Child, 2, 2, 0, 0, 0, 1)]
        [TestCase(CardKind.Child, CardKind.Person, 2, 2, 0, 0, 0, 0)]
        [TestCase(CardKind.Person, CardKind.Child, 2, 2, 0, 0, 0, 0)]
        [TestCase(CardKind.Child, CardKind.Fool, 2, 2, 0, 1, 0, 0)]
        [TestCase(CardKind.Fool, CardKind.Child, 2, 2, 0, 0, 0, 1)]
        [TestCase(CardKind.Child, CardKind.Child, 2, 2, 0, 0, 0, 0)]
        [TestCase(CardKind.Darkness, CardKind.Statue, 2, 2, 0, -1, 0, -2)]
        [TestCase(CardKind.Statue, CardKind.Darkness, 2, 2, 0, -2, 0, -1)]
        [TestCase(CardKind.Darkness, CardKind.Person, 2, 2, 0, -1, 0, -2)]
        [TestCase(CardKind.Person, CardKind.Darkness, 2, 2, 0, -2, 0, -1)]
        [TestCase(CardKind.Darkness, CardKind.Corpse, 2, 2, 0, -1, 0, -3)]
        [TestCase(CardKind.Corpse, CardKind.Darkness, 2, 2, 0, -3, 0, -1)]
        [TestCase(CardKind.Darkness, CardKind.Fool, 2, 2, 0, 0, 0, -2)]
        [TestCase(CardKind.Fool, CardKind.Darkness, 2, 2, 0, -2, 0, 0)]
        [TestCase(CardKind.Darkness, CardKind.Child, 2, 2, 0, -1, 0, -2)]
        [TestCase(CardKind.Child, CardKind.Darkness, 2, 2, 0, -2, 0, -1)]
        [TestCase(CardKind.Darkness, CardKind.Darkness, 2, 2, 0, -3, 0, -3)]
        [TestCase(CardKind.HeadlessBuddha, CardKind.Person, 2, 2, 0, 0, 0, -1)]
        [TestCase(CardKind.Person, CardKind.HeadlessBuddha, 2, 2, 0, -1, 0, 0)]
        [TestCase(CardKind.HeadlessBuddha, CardKind.Statue, 2, 2, 0, 0, 0, 0)]
        [TestCase(CardKind.HeadlessBuddha, CardKind.Silence, 2, 2, 0, 0, 0, 0)]
        [TestCase(CardKind.HeadlessBuddha, CardKind.HeadlessBuddha, 2, 2, 0, 0, 0, 0)]
        [TestCase(CardKind.Silence, CardKind.Person, 2, 2, 0, 0, 0, 2)]
        [TestCase(CardKind.Person, CardKind.Silence, 2, 2, 0, 2, 0, 0)]
        [TestCase(CardKind.Silence, CardKind.Corpse, 2, 2, 0, 0, 0, 1)]
        [TestCase(CardKind.Corpse, CardKind.Silence, 2, 2, 0, 1, 0, 0)]
        [TestCase(CardKind.Silence, CardKind.Statue, 2, 2, 0, 0, 0, 0)]
        [TestCase(CardKind.Silence, CardKind.Silence, 2, 2, 0, 0, 0, 0)]
        [TestCase(CardKind.GiantBuddha, CardKind.Statue, 2, 2, 0, 1, 0, 0)]
        [TestCase(CardKind.Statue, CardKind.GiantBuddha, 2, 2, 0, 0, 0, 1)]
        [TestCase(CardKind.GiantBuddha, CardKind.Person, 2, 2, 0, 1, 0, 1)]
        [TestCase(CardKind.Person, CardKind.GiantBuddha, 2, 2, 0, 1, 0, 1)]
        [TestCase(CardKind.GiantBuddha, CardKind.Corpse, 2, 2, 0, 1, 0, -1)]
        [TestCase(CardKind.Corpse, CardKind.GiantBuddha, 2, 2, 0, -1, 0, 1)]
        [TestCase(CardKind.GiantBuddha, CardKind.GiantBuddha, 2, 2, 0, 1, 0, 1)]
        [TestCase(CardKind.GiantBuddha, CardKind.Fool, 2, 2, 0, 2, 0, 0)]
        [TestCase(CardKind.Fool, CardKind.GiantBuddha, 2, 2, 0, 0, 0, 2)]
        [TestCase(CardKind.HeadlessBuddha, CardKind.Fool, 2, 2, 0, 1, 0, 0)]
        [TestCase(CardKind.Fool, CardKind.HeadlessBuddha, 2, 2, 0, 0, 0, 1)]
        [TestCase(CardKind.Silence, CardKind.Fool, 2, 2, 0, 1, 0, 0)]
        [TestCase(CardKind.Fool, CardKind.Silence, 2, 2, 0, 0, 0, 1)]
        [TestCase(CardKind.Resolute, CardKind.Fool, 2, 2, 0, 1, 0, 0)]
        [TestCase(CardKind.Fool, CardKind.Resolute, 2, 2, 0, 0, 0, 1)]
        [TestCase(CardKind.Resolute, CardKind.Statue, 2, 2, 0, 0, 0, -1)]
        [TestCase(CardKind.Statue, CardKind.Resolute, 2, 2, 0, -1, 0, 0)]
        [TestCase(CardKind.Resolute, CardKind.GiantBuddha, 2, 2, 0, 0, 0, -1)]
        [TestCase(CardKind.GiantBuddha, CardKind.Resolute, 2, 2, 0, -1, 0, 0)]
        [TestCase(CardKind.Resolute, CardKind.Person, 2, 2, 0, 0, 0, 0)]
        [TestCase(CardKind.Person, CardKind.Resolute, 2, 2, 0, 0, 0, 0)]
        [TestCase(CardKind.Resolute, CardKind.Corpse, 2, 2, 0, 0, 0, -1)]
        [TestCase(CardKind.Corpse, CardKind.Resolute, 2, 2, 0, -1, 0, 0)]
        [TestCase(CardKind.Resolute, CardKind.Resolute, 2, 2, 0, 0, 0, 0)]
        [TestCase(CardKind.Child, CardKind.Corpse, 2, 2, -1, 0, 0, -2)]
        [TestCase(CardKind.Corpse, CardKind.Child, 2, 2, 0, -2, -1, 0)]
        public void Resolve_MatchesRuleTable(
            CardKind playerCard,
            CardKind enemyCard,
            int playerFaithBefore,
            int enemyFaithBefore,
            int expectedPlayerHope,
            int expectedPlayerFaith,
            int expectedEnemyHope,
            int expectedEnemyFaith)
        {
            TurnResolution resolution = ResolveAll(
                playerCard, enemyCard, playerFaithBefore, enemyFaithBefore);

            Assert.AreEqual(expectedPlayerHope, resolution.PlayerHopeDelta, "player hope delta");
            Assert.AreEqual(expectedPlayerFaith, resolution.PlayerFaithDelta, "player faith delta");
            Assert.AreEqual(expectedEnemyHope, resolution.EnemyHopeDelta, "enemy hope delta");
            Assert.AreEqual(expectedEnemyFaith, resolution.EnemyFaithDelta, "enemy faith delta");
        }

        [Test]
        public void SingleEffects_AndCombos_AreSeparated()
        {
            BattleEffectContext selfContext = CreateContext(CardKind.Corpse, CardKind.Person, 2, 2);
            ApplySelfRules(selfContext, CardKind.Corpse, CardKind.Person);
            TurnResolution singles = ToResolution(selfContext);

            Assert.AreEqual(1, singles.Applications.Count);
            Assert.AreEqual(BattleRuleIds.CorpseSoloFaithLoss, singles.Applications[0].RuleId);
            Assert.AreEqual(0, singles.PlayerHopeDelta);
            Assert.AreEqual(-1, singles.PlayerFaithDelta);
            Assert.AreEqual(0, singles.EnemyFaithDelta);

            BattleEffectContext comboContext = CreateContext(CardKind.Corpse, CardKind.Person, 2, 2);
            ApplyMatchupRules(comboContext, CardKind.Corpse, CardKind.Person);
            TurnResolution combos = ToResolution(comboContext);

            Assert.AreEqual(1, combos.Applications.Count);
            Assert.AreEqual(BattleRuleIds.PersonVsCorpseHopeLoss, combos.Applications[0].RuleId);
            Assert.AreEqual(0, combos.PlayerHopeDelta);
            Assert.AreEqual(-1, combos.EnemyHopeDelta);
        }

        [Test]
        public void ChildVsStatue_OnlyCombo()
        {
            BattleEffectContext selfContext = CreateContext(CardKind.Child, CardKind.Statue, 2, 2);
            ApplySelfRules(selfContext, CardKind.Child, CardKind.Statue);
            Assert.AreEqual(0, ToResolution(selfContext).Applications.Count);

            BattleEffectContext comboContext = CreateContext(CardKind.Child, CardKind.Statue, 2, 2);
            ApplyMatchupRules(comboContext, CardKind.Child, CardKind.Statue);
            TurnResolution combos = ToResolution(comboContext);

            Assert.AreEqual(1, combos.Applications.Count);
            Assert.AreEqual(BattleRuleIds.ChildVsStatueGain, combos.Applications[0].RuleId);
            Assert.AreEqual(1, combos.PlayerFaithDelta);
        }

        [Test]
        public void ChildVsStatue_AppliesChildGain()
        {
            TurnResolution resolution = ResolveAll(
                CardKind.Child, CardKind.Statue, 2, 2);

            Assert.AreEqual(1, resolution.Applications.Count);
            Assert.AreEqual(BattleRuleIds.ChildVsStatueGain, resolution.Applications[0].RuleId);
            Assert.AreEqual(1, resolution.PlayerFaithDelta);
            Assert.AreEqual(0, resolution.EnemyFaithDelta);
        }

        [Test]
        public void FoolVsStatue_GivesOpponentOneFaith()
        {
            TurnResolution resolution = ResolveAll(
                CardKind.Fool, CardKind.Statue, 2, 2);

            Assert.AreEqual(1, resolution.Applications.Count);
            Assert.AreEqual(BattleRuleIds.FoolSoloOpponentFaithGain, resolution.Applications[0].RuleId);
            Assert.AreEqual(0, resolution.PlayerFaithDelta);
            Assert.AreEqual(1, resolution.EnemyFaithDelta);
        }

        [Test]
        public void CorpseVsFool_CorpseSoloPlusFoolGift()
        {
            TurnResolution resolution = ResolveAll(
                CardKind.Corpse, CardKind.Fool, 2, 2);

            Assert.AreEqual(2, resolution.Applications.Count);
            Assert.AreEqual(BattleRuleIds.CorpseSoloFaithLoss, resolution.Applications[0].RuleId);
            Assert.AreEqual(BattleRuleIds.FoolSoloOpponentFaithGain, resolution.Applications[1].RuleId);
            Assert.AreEqual(0, resolution.PlayerFaithDelta);
            Assert.AreEqual(0, resolution.EnemyFaithDelta);
        }

        [Test]
        public void Darkness_AppliesOwnerMinusOneOpponentMinusTwo()
        {
            TurnResolution resolution = ResolveAll(
                CardKind.Darkness, CardKind.HeadlessBuddha, 2, 2);

            Assert.AreEqual(2, resolution.Applications.Count);
            Assert.AreEqual(BattleRuleIds.DarknessSoloFaithLoss, resolution.Applications[0].RuleId);
            Assert.AreEqual(BattleRuleIds.DarknessSoloFaithLoss, resolution.Applications[1].RuleId);
            Assert.AreEqual(-1, resolution.PlayerFaithDelta);
            Assert.AreEqual(-2, resolution.EnemyFaithDelta);
        }

        [Test]
        public void PersonVsCorpse_ComboAndCorpseSolo()
        {
            TurnResolution resolution = ResolveAll(
                CardKind.Person, CardKind.Corpse, 2, 2);

            Assert.AreEqual(2, resolution.Applications.Count);
            Assert.IsTrue(resolution.Applications.Any(a => a.RuleId == BattleRuleIds.CorpseSoloFaithLoss));
            Assert.IsTrue(resolution.Applications.Any(a => a.RuleId == BattleRuleIds.PersonVsCorpseHopeLoss));
            Assert.AreEqual(0, resolution.PlayerFaithDelta);
            Assert.AreEqual(-1, resolution.EnemyFaithDelta);
            Assert.AreEqual(-1, resolution.PlayerHopeDelta);
        }

        [Test]
        public void SilenceVsCorpse_StacksWithCorpseSolo()
        {
            TurnResolution resolution = ResolveAll(
                CardKind.Silence, CardKind.Corpse, 2, 2);

            Assert.AreEqual(2, resolution.Applications.Count);
            Assert.AreEqual(BattleRuleIds.CorpseSoloFaithLoss, resolution.Applications[0].RuleId);
            Assert.AreEqual(BattleRuleIds.SilenceVsCorpseGain, resolution.Applications[1].RuleId);
            Assert.AreEqual(0, resolution.PlayerFaithDelta);
            Assert.AreEqual(1, resolution.EnemyFaithDelta);
        }

        [Test]
        public void HeadlessBuddhaVsPerson_HitsPersonSideOnly()
        {
            TurnResolution resolution = ResolveAll(
                CardKind.HeadlessBuddha, CardKind.Person, 2, 2);

            Assert.AreEqual(1, resolution.Applications.Count);
            Assert.AreEqual(BattleRuleIds.HeadlessBuddhaVsPersonFaithLoss, resolution.Applications[0].RuleId);
            Assert.AreEqual(0, resolution.PlayerFaithDelta);
            Assert.AreEqual(-1, resolution.EnemyFaithDelta);
        }

        [Test]
        public void GiantBuddhaVsPerson_GivesPersonSideOneFaith()
        {
            TurnResolution resolution = ResolveAll(
                CardKind.GiantBuddha, CardKind.Person, 2, 2);

            Assert.AreEqual(2, resolution.Applications.Count);
            Assert.IsTrue(resolution.Applications.Any(a => a.RuleId == BattleRuleIds.GiantBuddhaSoloFaithGain));
            Assert.IsTrue(resolution.Applications.Any(a => a.RuleId == BattleRuleIds.GiantBuddhaVsPersonFaithGain));
            Assert.AreEqual(1, resolution.PlayerFaithDelta);
            Assert.AreEqual(1, resolution.EnemyFaithDelta);
        }

        [Test]
        public void ChildVsCorpse_ChildLosesHopeCorpseLosesFaith()
        {
            TurnResolution resolution = ResolveAll(
                CardKind.Child, CardKind.Corpse, 2, 2);

            Assert.AreEqual(3, resolution.Applications.Count);
            Assert.IsTrue(resolution.Applications.Any(a => a.RuleId == BattleRuleIds.CorpseSoloFaithLoss));
            Assert.IsTrue(resolution.Applications.Any(a => a.RuleId == BattleRuleIds.ChildVsCorpseHopeLoss));
            Assert.AreEqual(-1, resolution.PlayerHopeDelta);
            Assert.AreEqual(0, resolution.PlayerFaithDelta);
            Assert.AreEqual(0, resolution.EnemyHopeDelta);
            Assert.AreEqual(-2, resolution.EnemyFaithDelta);
        }

        [Test]
        public void PersonVsPerson_OnlyCombo()
        {
            TurnResolution resolution = ResolveAll(
                CardKind.Person, CardKind.Person, 2, 2);

            Assert.AreEqual(2, resolution.Applications.Count);
            Assert.AreEqual(2, resolution.Applications.Count(a => a.RuleId == BattleRuleIds.PersonVsPersonBase));
            Assert.AreEqual(-1, resolution.PlayerFaithDelta);
            Assert.AreEqual(-1, resolution.EnemyFaithDelta);
        }

        [Test]
        public void PersonVsPerson_HigherFaith_StillBothMinusOne()
        {
            TurnResolution resolution = ResolveAll(
                CardKind.Person, CardKind.Person, 3, 1);

            Assert.AreEqual(2, resolution.Applications.Count);
            Assert.AreEqual(-1, resolution.PlayerFaithDelta);
            Assert.AreEqual(-1, resolution.EnemyFaithDelta);
        }

        private static TurnResolution ResolveAll(
            CardKind playerCard,
            CardKind enemyCard,
            int playerFaith,
            int enemyFaith)
        {
            BattleEffectContext context = CreateContext(
                playerCard, enemyCard, playerFaith, enemyFaith);
            ApplySelfRules(context, playerCard, enemyCard);
            ApplyMatchupRules(context, playerCard, enemyCard);
            return ToResolution(context);
        }

        private static BattleEffectContext CreateContext(
            CardKind playerCard,
            CardKind enemyCard,
            int playerFaith,
            int enemyFaith)
        {
            BattleSideState player = new BattleSideState(BattleSide.Player)
            {
                Hope = 3,
                Faith = playerFaith
            };
            BattleSideState enemy = new BattleSideState(BattleSide.Enemy)
            {
                Hope = 3,
                Faith = enemyFaith
            };

            return new BattleEffectContext(
                playerCard,
                enemyCard,
                1,
                1,
                player,
                enemy,
                new BattleRng(1),
                new BattleRng(2));
        }

        private static void ApplySelfRules(
            BattleEffectContext context,
            CardKind playerCard,
            CardKind enemyCard)
        {
            foreach (ICardSelfEffectRule rule in CardEffectCatalog.Default.SelfEffectRules)
            {
                if (rule.Matches(playerCard))
                {
                    rule.Apply(context, BattleSide.Player, playerCard);
                }
                if (rule.Matches(enemyCard))
                {
                    rule.Apply(context, BattleSide.Enemy, enemyCard);
                }
            }
        }

        private static void ApplyMatchupRules(
            BattleEffectContext context,
            CardKind playerCard,
            CardKind enemyCard)
        {
            foreach (IMatchupRule rule in CardEffectCatalog.Default.MatchupRules)
            {
                if (rule.Matches(playerCard, enemyCard))
                {
                    rule.Apply(context, playerCard, enemyCard);
                }
            }
        }

        private static TurnResolution ToResolution(BattleEffectContext context)
        {
            return new TurnResolution(new List<RuleApplication>(context.Applications));
        }
    }
}
