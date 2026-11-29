using InTheCave.Battle.Core;
using NUnit.Framework;

namespace InTheCave.Battle.Tests
{
    public class PairResolutionTests
    {
        private static PairResolution Resolve(
            CardKind playerCard,
            CardKind enemyCard,
            int playerHope = 5,
            int playerFaith = 5,
            int enemyHope = 5,
            int enemyFaith = 5,
            BattleConfig config = null,
            int playerResolutePlays = 0,
            int enemyResolutePlays = 0)
        {
            return PairResolutionRules.Resolve(
                1, playerCard, enemyCard,
                playerHope, playerFaith, enemyHope, enemyFaith,
                playerResolutePlays, enemyResolutePlays,
                config ?? BattleConfig.Default,
                CardCatalog.Default,
                CardEffectRegistry.Default);
        }

        [Test]
        public void PersonVsStatue_TieAtEqualStrength()
        {
            PairResolution pair = Resolve(CardKind.Person, CardKind.Statue);

            Assert.AreEqual(5, pair.PlayerStrength);
            Assert.AreEqual(5, pair.EnemyStrength);
            Assert.AreEqual(PairOutcome.Tie, pair.Outcome);
            Assert.AreEqual(1, pair.PlayerFaithLoss);
            Assert.AreEqual(1, pair.EnemyFaithLoss);
            Assert.AreEqual(4, pair.PlayerFaithAfter);
            Assert.AreEqual(4, pair.EnemyFaithAfter);
        }

        [Test]
        public void PersonVsCorpse_HigherStrengthWins_ButCorpseSelfLosses()
        {
            PairResolution pair = Resolve(CardKind.Person, CardKind.Corpse);

            Assert.AreEqual(PairOutcome.PlayerWin, pair.Outcome);
            Assert.AreEqual(0, pair.PlayerFaithLoss);
            Assert.AreEqual(3, pair.EnemyFaithLoss); // 2 base + 1 self
            Assert.AreEqual(2, pair.EnemyFaithAfter);
            Assert.IsFalse(pair.ForcedWinnerApplied);
        }

        [TestCase(CardKind.Statue)]
        [TestCase(CardKind.GiantBuddha)]
        public void CorpseBeatsBuddhaClass_RegardlessOfStrength(CardKind buddha)
        {
            PairResolution pair = Resolve(CardKind.Corpse, buddha);

            Assert.AreEqual(PairOutcome.PlayerWin, pair.Outcome);
            Assert.IsTrue(pair.ForcedWinnerApplied);
            Assert.AreEqual(1, pair.PlayerStrength);
            Assert.AreEqual(1, pair.PlayerFaithLoss); // corpse self
            Assert.AreEqual(4, pair.PlayerFaithAfter);
            Assert.AreEqual(0, pair.EnemyFaithLoss); // HOPE loss replaces FAITH loss
            Assert.AreEqual(5, pair.EnemyFaithAfter);
            Assert.AreEqual(4, pair.EnemyHopeAfter); // opponent lost the pair
        }

        [Test]
        public void CorpseVsHeadless_ForcesWin_ButHeadDrainsCorpseFaith()
        {
            PairResolution pair = Resolve(CardKind.Corpse, CardKind.HeadlessBuddha);

            Assert.AreEqual(PairOutcome.PlayerWin, pair.Outcome);
            Assert.IsTrue(pair.ForcedWinnerApplied);
            Assert.AreEqual(2, pair.PlayerFaithLoss); // corpse self + head opponent drain
            Assert.AreEqual(3, pair.PlayerFaithAfter);
            Assert.AreEqual(0, pair.EnemyFaithLoss); // HOPE loss replaces FAITH loss
            Assert.AreEqual(5, pair.EnemyFaithAfter);
            Assert.AreEqual(4, pair.EnemyHopeAfter);
        }

        [Test]
        public void CorpseBeatsBuddhaClass_ForEnemyOwnerToo()
        {
            PairResolution pair = Resolve(CardKind.Statue, CardKind.Corpse);

            Assert.AreEqual(PairOutcome.EnemyWin, pair.Outcome);
            Assert.IsTrue(pair.ForcedWinnerApplied);
            Assert.AreEqual(0, pair.PlayerFaithLoss); // HOPE loss replaces FAITH loss
            Assert.AreEqual(5, pair.PlayerFaithAfter);
            Assert.AreEqual(4, pair.PlayerHopeAfter); // corpse owner won -> player HOPE-1
            Assert.AreEqual(1, pair.EnemyFaithLoss); // corpse self
            Assert.AreEqual(4, pair.EnemyFaithAfter);
        }

        [Test]
        public void CorpseVsPerson_DoesNotForce_AndSelfLosses()
        {
            PairResolution pair = Resolve(CardKind.Corpse, CardKind.Person);

            Assert.AreEqual(PairOutcome.EnemyWin, pair.Outcome);
            Assert.IsFalse(pair.ForcedWinnerApplied);
            Assert.AreEqual(3, pair.PlayerFaithLoss); // 2 base + 1 self
            Assert.AreEqual(2, pair.PlayerFaithAfter);
            Assert.AreEqual(0, pair.EnemyFaithLoss);
        }

        [Test]
        public void CorpseVsCorpse_IsTie_BothSelfLoss()
        {
            PairResolution pair = Resolve(CardKind.Corpse, CardKind.Corpse);

            Assert.AreEqual(PairOutcome.Tie, pair.Outcome);
            Assert.AreEqual(2, pair.PlayerFaithLoss);
            Assert.AreEqual(2, pair.EnemyFaithLoss);
            Assert.AreEqual(3, pair.PlayerFaithAfter);
            Assert.AreEqual(3, pair.EnemyFaithAfter);
        }

        [Test]
        public void Headless_StrengthUsesFaith()
        {
            Assert.AreEqual(5, Resolve(CardKind.HeadlessBuddha, CardKind.Statue).PlayerStrength);
            Assert.AreEqual(2, Resolve(CardKind.HeadlessBuddha, CardKind.Statue, 5, 2, 5, 5).PlayerStrength);
        }

        [Test]
        public void Headless_MakesOpponentLoseFaith()
        {
            PairResolution pair = Resolve(CardKind.HeadlessBuddha, CardKind.Person);

            Assert.AreEqual(5, pair.PlayerStrength);
            Assert.AreEqual(5, pair.EnemyStrength);
            Assert.AreEqual(PairOutcome.Tie, pair.Outcome);
            Assert.IsFalse(pair.ForcedWinnerApplied);
            Assert.AreEqual(1, pair.PlayerFaithLoss);
            Assert.AreEqual(2, pair.EnemyFaithLoss);
        }

        [Test]
        public void HeadlessVsStatue_WinsAfterDrainingStatueFaithBeforeStrength()
        {
            PairResolution pair = Resolve(CardKind.HeadlessBuddha, CardKind.Statue);

            Assert.AreEqual(PairOutcome.PlayerWin, pair.Outcome);
            Assert.AreEqual(0, pair.PlayerFaithLoss);
            Assert.AreEqual(3, pair.EnemyFaithLoss); // 1 drain + 2 base
            Assert.AreEqual(2, pair.EnemyFaithAfter);
        }

        [Test]
        public void HeadlessVsCorpse_CorpseForcesAndPunishesHope()
        {
            PairResolution pair = Resolve(CardKind.HeadlessBuddha, CardKind.Corpse);

            Assert.AreEqual(PairOutcome.EnemyWin, pair.Outcome);
            Assert.IsTrue(pair.ForcedWinnerApplied);
            Assert.AreEqual(4, pair.PlayerHopeAfter); // corpse owner won -> player HOPE-1
            Assert.AreEqual(0, pair.PlayerFaithLoss); // HOPE loss replaces FAITH loss
            Assert.AreEqual(5, pair.PlayerFaithAfter);
            Assert.AreEqual(2, pair.EnemyFaithLoss); // corpse self + BUDDHA HEAD effect
            Assert.AreEqual(3, pair.EnemyFaithAfter);
        }

        [Test]
        public void Child_HasHopePlusOneStrength()
        {
            PairResolution pair = Resolve(CardKind.Child, CardKind.Corpse);

            Assert.AreEqual(6, pair.PlayerStrength);
        }

        [Test]
        public void Child_LosesToCorpse_RegardlessOfStrength()
        {
            PairResolution pair = Resolve(CardKind.Child, CardKind.Corpse);

            Assert.AreEqual(6, pair.PlayerStrength);
            Assert.AreEqual(1, pair.EnemyStrength);
            Assert.AreEqual(PairOutcome.EnemyWin, pair.Outcome);
            Assert.IsTrue(pair.ForcedWinnerApplied);
            Assert.AreEqual(2, pair.PlayerFaithLoss);
            Assert.AreEqual(3, pair.PlayerFaithAfter);
            Assert.AreEqual(1, pair.EnemyFaithLoss); // corpse self-loss
            Assert.AreEqual(4, pair.EnemyFaithAfter);
        }

        [Test]
        public void Child_BeatsPerson_Normally()
        {
            PairResolution pair = Resolve(CardKind.Child, CardKind.Person);

            Assert.AreEqual(PairOutcome.PlayerWin, pair.Outcome);
            Assert.IsFalse(pair.ForcedWinnerApplied);
            Assert.AreEqual(0, pair.PlayerFaithLoss);
            Assert.AreEqual(2, pair.EnemyFaithLoss);
            Assert.AreEqual(3, pair.EnemyFaithAfter);
        }

        [Test]
        public void ChildVsChild_IsTie()
        {
            PairResolution pair = Resolve(CardKind.Child, CardKind.Child);

            Assert.AreEqual(PairOutcome.Tie, pair.Outcome);
            Assert.AreEqual(1, pair.PlayerFaithLoss);
            Assert.AreEqual(1, pair.EnemyFaithLoss);
        }

        [Test]
        public void Cave_SwapsForcedLossIntoWin()
        {
            PairResolution pair = Resolve(CardKind.Cave, CardKind.Corpse);

            Assert.AreEqual(5, pair.PlayerStrength);
            Assert.AreEqual(1, pair.EnemyStrength);
            Assert.IsTrue(pair.ForcedWinnerApplied);
            Assert.IsTrue(pair.ResultSwapped);
            Assert.AreEqual(PairOutcome.PlayerWin, pair.Outcome);
            Assert.AreEqual(0, pair.PlayerFaithLoss);
            Assert.AreEqual(3, pair.EnemyFaithLoss); // corpse base 2 + self 1
            Assert.AreEqual(2, pair.EnemyFaithAfter);
        }

        [Test]
        public void Cave_SwapsWinIntoLoss()
        {
            PairResolution pair = Resolve(CardKind.Cave, CardKind.Person, 5, 5, 4, 5);

            Assert.AreEqual(5, pair.PlayerStrength);
            Assert.AreEqual(4, pair.EnemyStrength);
            Assert.AreEqual(PairOutcome.EnemyWin, pair.Outcome);
            Assert.IsTrue(pair.ResultSwapped);
            Assert.AreEqual(2, pair.PlayerFaithLoss);
        }

        [Test]
        public void Cave_SwapsLossIntoWin()
        {
            PairResolution pair = Resolve(CardKind.Cave, CardKind.Person, 2, 5, 5, 5);

            Assert.AreEqual(2, pair.PlayerStrength);
            Assert.AreEqual(5, pair.EnemyStrength);
            Assert.AreEqual(PairOutcome.PlayerWin, pair.Outcome);
            Assert.IsTrue(pair.ResultSwapped);
            Assert.AreEqual(2, pair.EnemyFaithLoss);
        }

        [Test]
        public void Cave_TieDoesNotChange()
        {
            PairResolution pair = Resolve(CardKind.Cave, CardKind.Person);

            Assert.AreEqual(5, pair.PlayerStrength);
            Assert.AreEqual(5, pair.EnemyStrength);
            Assert.AreEqual(PairOutcome.Tie, pair.Outcome);
            Assert.IsFalse(pair.ResultSwapped);
            Assert.AreEqual(1, pair.PlayerFaithLoss);
            Assert.AreEqual(1, pair.EnemyFaithLoss);
        }

        [Test]
        public void CaveVsCave_TwoSwapsCancel()
        {
            PairResolution pair = Resolve(CardKind.Cave, CardKind.Cave);

            Assert.AreEqual(5, pair.PlayerStrength);
            Assert.AreEqual(5, pair.EnemyStrength);
            Assert.AreEqual(PairOutcome.Tie, pair.Outcome);
            Assert.IsFalse(pair.ResultSwapped);
            Assert.AreEqual(1, pair.PlayerFaithLoss);
            Assert.AreEqual(1, pair.EnemyFaithLoss);
        }

        [Test]
        public void Peace_ReducesBaseFaithLossForBoth()
        {
            PairResolution pair = Resolve(CardKind.Silence, CardKind.Person);

            Assert.AreEqual(1, pair.PlayerStrength);
            Assert.AreEqual(PairOutcome.EnemyWin, pair.Outcome);
            Assert.AreEqual(1, pair.PlayerFaithLoss); // base 2, reduced by 1
            Assert.AreEqual(4, pair.PlayerFaithAfter);
            Assert.AreEqual(5, pair.EnemyFaithAfter);
        }

        [Test]
        public void PeaceVsCorpse_Ties_AndOnlyCorpseSelfLosses()
        {
            PairResolution pair = Resolve(CardKind.Silence, CardKind.Corpse);

            Assert.AreEqual(PairOutcome.Tie, pair.Outcome);
            Assert.AreEqual(0, pair.PlayerFaithLoss); // tie 1, reduced to 0
            Assert.AreEqual(1, pair.EnemyFaithLoss);  // corpse self-loss only
            Assert.AreEqual(5, pair.PlayerHopeAfter); // no HOPE loss on a tie
            Assert.AreEqual(4, pair.EnemyFaithAfter);
        }

        [Test]
        public void Giant_GainsFaithBeforeStrengthCalculation()
        {
            PairResolution pair = Resolve(CardKind.GiantBuddha, CardKind.Statue, 5, 4, 5, 5);

            Assert.AreEqual(5, pair.PlayerStrength);
            Assert.AreEqual(5, pair.EnemyStrength);
            Assert.AreEqual(PairOutcome.Tie, pair.Outcome);
            Assert.AreEqual(4, pair.PlayerFaithAfter);
            Assert.AreEqual(4, pair.EnemyFaithAfter);
        }

        [Test]
        public void Giant_AtFaithCap_DoesNotOverflow()
        {
            PairResolution pair = Resolve(CardKind.GiantBuddha, CardKind.Statue);

            Assert.AreEqual(5, pair.PlayerStrength);
            Assert.AreEqual(PairOutcome.Tie, pair.Outcome);
            Assert.AreEqual(4, pair.PlayerFaithAfter);
            Assert.IsFalse(pair.PlayerChange.FaithDepleted);
        }

        [Test]
        public void Giant_GainsTwoFaithBeforeStrengthCalculation()
        {
            PairResolution pair = Resolve(CardKind.GiantBuddha, CardKind.Statue, 5, 3, 5, 5);

            Assert.AreEqual(5, pair.PlayerStrength); // 3 + 2 FAITH
            Assert.AreEqual(5, pair.EnemyStrength);
            Assert.AreEqual(PairOutcome.Tie, pair.Outcome);
            Assert.AreEqual(4, pair.PlayerFaithAfter);
        }

        [Test]
        public void Resolute_StrengthIsTwoOnFirstPlay_ThreeOnSecond()
        {
            PairResolution first = Resolve(
                CardKind.Resolute, CardKind.Statue, 5, 5, 5, 5,
                playerResolutePlays: 0);
            PairResolution second = Resolve(
                CardKind.Resolute, CardKind.Statue, 5, 5, 5, 5,
                playerResolutePlays: 1);

            Assert.AreEqual(2, first.PlayerStrength);
            Assert.AreEqual(3, second.PlayerStrength);
        }

        [Test]
        public void Resolute_ReducesItsOwnFaithLossOnDefeat()
        {
            PairResolution pair = Resolve(CardKind.Resolute, CardKind.Statue);

            Assert.AreEqual(PairOutcome.EnemyWin, pair.Outcome);
            Assert.AreEqual(1, pair.PlayerFaithLoss); // base 2, reduced by 1
            Assert.AreEqual(4, pair.PlayerFaithAfter);
        }

        [Test]
        public void Resolute_TieLossCanBeReducedToZero()
        {
            PairResolution pair = Resolve(
                CardKind.Resolute, CardKind.Person, 5, 5, 2, 5,
                playerResolutePlays: 0);

            Assert.AreEqual(2, pair.PlayerStrength);
            Assert.AreEqual(2, pair.EnemyStrength);
            Assert.AreEqual(PairOutcome.Tie, pair.Outcome);
            Assert.AreEqual(0, pair.PlayerFaithLoss);
            Assert.AreEqual(1, pair.EnemyFaithLoss);
        }

        [Test]
        public void FaithDepletionWithHope_ConsumesOneHopeAndRefills()
        {
            PairResolution pair = Resolve(CardKind.Person, CardKind.Statue, 1, 1, 5, 5);

            // strengths are 1 vs 5 -> enemy wins; player loses 2 and depletes.
            Assert.AreEqual(PairOutcome.EnemyWin, pair.Outcome);
            Assert.AreEqual(0, pair.PlayerHopeAfter);
            Assert.AreEqual(5, pair.PlayerFaithAfter);
            Assert.IsTrue(pair.PlayerChange.FaithDepleted);
            Assert.IsTrue(pair.PlayerChange.FaithDepletionPaid);
        }

        [Test]
        public void SimultaneousFaithDepletion_CanBringBothHopesToZero()
        {
            PairResolution pair = Resolve(CardKind.Person, CardKind.Person, 1, 1, 1, 1);

            Assert.AreEqual(PairOutcome.Tie, pair.Outcome);
            Assert.AreEqual(0, pair.PlayerHopeAfter);
            Assert.AreEqual(0, pair.EnemyHopeAfter);
            Assert.AreEqual(BattleOutcome.Draw,
                BattleOutcomeRules.Determine(pair.PlayerHopeAfter, pair.EnemyHopeAfter));
        }

        [Test]
        public void PositiveFaith_IsClampedWithoutOverflow()
        {
            ResourceChange change = BattleResourceRules.Apply(
                2, 5, 0, 3, BattleConfig.Default);

            Assert.AreEqual(2, change.Hope);
            Assert.AreEqual(5, change.Faith);
            Assert.IsFalse(change.FaithDepleted);
        }

        [Test]
        public void HopeOnly_DeterminesOutcome()
        {
            Assert.AreEqual(BattleOutcome.EnemyWin, BattleOutcomeRules.Determine(0, 3));
            Assert.AreEqual(BattleOutcome.PlayerWin, BattleOutcomeRules.Determine(3, 0));
            Assert.AreEqual(BattleOutcome.Draw, BattleOutcomeRules.Determine(0, 0));
            Assert.AreEqual(BattleOutcome.None, BattleOutcomeRules.Determine(3, 3));
        }

        [Test]
        public void PairResolutionFormatter_MarksLabyrinthSwap()
        {
            PairResolution pair = Resolve(CardKind.Cave, CardKind.Corpse);
            string text = PairResolutionFormatter.Format(
                pair, CardCatalog.Default, BattleConfig.Default, "The Stupid");

            StringAssert.Contains("CAVE swap", text);
        }

        [Test]
        public void PairResolutionFormatter_ShowsRoundPairStrengthAndWinner()
        {
            PairResolution pair = Resolve(CardKind.Statue, CardKind.Corpse);
            string text = PairResolutionFormatter.Format(
                pair, CardCatalog.Default, BattleConfig.Default, "The Stupid", 2);

            StringAssert.Contains("ROUND 2 · PAIR 1", text);
            StringAssert.Contains("STR 5 : 1", text);
            StringAssert.Contains("The Stupid wins", text);
        }

        [Test]
        public void PairResolutionFormatter_IncludesStrengthAndLoss()
        {
            PairResolution pair = Resolve(CardKind.Corpse, CardKind.Statue);
            string text = PairResolutionFormatter.Format(
                pair, CardCatalog.Default, BattleConfig.Default, "The Stupid");

            StringAssert.Contains("PAIR 1", text);
            StringAssert.Contains("STR 1", text);
            StringAssert.Contains("The Stupid", text);
            StringAssert.Contains("HOPE", text);
        }
    }
}
