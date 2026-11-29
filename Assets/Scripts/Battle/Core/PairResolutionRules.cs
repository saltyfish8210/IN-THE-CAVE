using System;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 一对牌的纯结算：强度前登记全部效果 → 强度 → 胜负（含强制）→ 交换 →
    /// 基础损失/保护/减伤 → 资源归一化。不修改任何 BattleSideState。
    /// </summary>
    public static class PairResolutionRules
    {
        public static PairResolution Resolve(
            int pairNumber,
            CardKind playerCard,
            CardKind enemyCard,
            int playerHope,
            int playerFaith,
            int enemyHope,
            int enemyFaith,
            BattleConfig config,
            CardCatalog cards,
            CardEffectRegistry effects)
        {
            return Resolve(
                pairNumber, playerCard, enemyCard,
                playerHope, playerFaith, enemyHope, enemyFaith,
                0, 0, config, cards, effects);
        }

        public static PairResolution Resolve(
            int pairNumber,
            CardKind playerCard,
            CardKind enemyCard,
            int playerHope,
            int playerFaith,
            int enemyHope,
            int enemyFaith,
            int playerResolutePlays,
            int enemyResolutePlays,
            BattleConfig config,
            CardCatalog cards,
            CardEffectRegistry effects)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));
            if (cards == null) throw new ArgumentNullException(nameof(cards));
            if (effects == null) throw new ArgumentNullException(nameof(effects));

            CardDefinition playerDefinition = cards.Get(playerCard);
            CardDefinition enemyDefinition = cards.Get(enemyCard);

            CardPairContext context = new CardPairContext(
                pairNumber,
                playerCard,
                enemyCard,
                playerDefinition,
                enemyDefinition,
                playerHope,
                playerFaith,
                enemyHope,
                enemyFaith,
                playerResolutePlays,
                enemyResolutePlays);

            effects.Get(playerDefinition.Effect).OnBeforeStrength(context, BattleSide.Player);
            effects.Get(enemyDefinition.Effect).OnBeforeStrength(context, BattleSide.Enemy);

            int playerHopeForStrength = Clamp(
                playerHope + context.HopeDelta(BattleSide.Player), 0, config.MaxHope);
            int playerFaithForStrength = Clamp(
                playerFaith + context.FaithDelta(BattleSide.Player), 0, config.MaxFaith);
            int enemyHopeForStrength = Clamp(
                enemyHope + context.HopeDelta(BattleSide.Enemy), 0, config.MaxHope);
            int enemyFaithForStrength = Clamp(
                enemyFaith + context.FaithDelta(BattleSide.Enemy), 0, config.MaxFaith);

            context.SetStrength(BattleSide.Player,
                CardStrengthEvaluator.Evaluate(playerDefinition, playerHopeForStrength, playerFaithForStrength)
                + context.StrengthBonus(BattleSide.Player));
            context.SetStrength(BattleSide.Enemy,
                CardStrengthEvaluator.Evaluate(enemyDefinition, enemyHopeForStrength, enemyFaithForStrength)
                + context.StrengthBonus(BattleSide.Enemy));

            PairOutcome outcome;
            if (context.ForcedWinner.HasValue)
            {
                outcome = context.ForcedWinner.Value == BattleSide.Player
                    ? PairOutcome.PlayerWin
                    : PairOutcome.EnemyWin;
            }
            else if (context.Strength(BattleSide.Player) > context.Strength(BattleSide.Enemy))
            {
                outcome = PairOutcome.PlayerWin;
            }
            else if (context.Strength(BattleSide.Enemy) > context.Strength(BattleSide.Player))
            {
                outcome = PairOutcome.EnemyWin;
            }
            else
            {
                outcome = PairOutcome.Tie;
            }

            bool swapRequested = context.ResultSwapCount % 2 == 1;
            PairOutcome beforeSwap = outcome;
            if (swapRequested)
            {
                outcome = SwapOutcome(outcome);
            }
            bool resultSwapped = swapRequested && outcome != beforeSwap;
            context.SetOutcome(outcome);

            int playerBaseLoss = 0;
            int enemyBaseLoss = 0;
            if (outcome == PairOutcome.PlayerWin)
            {
                enemyBaseLoss = config.PairLoserFaithLoss;
            }
            else if (outcome == PairOutcome.EnemyWin)
            {
                playerBaseLoss = config.PairLoserFaithLoss;
            }
            else
            {
                playerBaseLoss = config.PairTieFaithLoss;
                enemyBaseLoss = config.PairTieFaithLoss;
            }

            bool playerLossReplaced = outcome == PairOutcome.EnemyWin
                                      && context.DefeatFaithLossReplaced(BattleSide.Player);
            bool enemyLossReplaced = outcome == PairOutcome.PlayerWin
                                     && context.DefeatFaithLossReplaced(BattleSide.Enemy);
            if (playerLossReplaced)
            {
                playerBaseLoss = 0;
            }
            if (enemyLossReplaced)
            {
                enemyBaseLoss = 0;
            }

            context.SetFaithLoss(BattleSide.Player, playerBaseLoss);
            context.SetFaithLoss(BattleSide.Enemy, enemyBaseLoss);

            // CORPSE vs Buddha-class: the loser pays HOPE instead of FAITH.
            if (enemyLossReplaced)
            {
                context.AddHopeDelta(BattleSide.Enemy, -context.DefeatHopeLoss(BattleSide.Enemy));
            }
            if (playerLossReplaced)
            {
                context.AddHopeDelta(BattleSide.Player, -context.DefeatHopeLoss(BattleSide.Player));
            }

            // RESOLUTE: its own FAITH loss is reduced by 1 when it loses or ties.
            if (outcome == PairOutcome.Tie)
            {
                context.SetFaithLoss(BattleSide.Player,
                    Math.Max(0, context.FaithLoss(BattleSide.Player) - context.FaithLossReduction(BattleSide.Player)));
                context.SetFaithLoss(BattleSide.Enemy,
                    Math.Max(0, context.FaithLoss(BattleSide.Enemy) - context.FaithLossReduction(BattleSide.Enemy)));
            }
            else if (outcome == PairOutcome.EnemyWin)
            {
                context.SetFaithLoss(BattleSide.Player,
                    Math.Max(0, context.FaithLoss(BattleSide.Player) - context.FaithLossReduction(BattleSide.Player)));
            }
            else
            {
                context.SetFaithLoss(BattleSide.Enemy,
                    Math.Max(0, context.FaithLoss(BattleSide.Enemy) - context.FaithLossReduction(BattleSide.Enemy)));
            }

            int playerFaithLoss = Math.Max(0, context.FaithLoss(BattleSide.Player));
            int enemyFaithLoss = Math.Max(0, context.FaithLoss(BattleSide.Enemy));

            // Pre-strength gains (e.g. GIANT BUDDHA +1 FAITH) are capped before
            // the pair's loss is applied, so a gain at the cap cannot offset a loss.
            int playerHopeBeforeLoss = Clamp(
                playerHope + context.HopeDelta(BattleSide.Player), 0, config.MaxHope);
            int playerFaithBeforeLoss = Clamp(
                playerFaith + context.FaithDelta(BattleSide.Player), 0, config.MaxFaith);
            int enemyHopeBeforeLoss = Clamp(
                enemyHope + context.HopeDelta(BattleSide.Enemy), 0, config.MaxHope);
            int enemyFaithBeforeLoss = Clamp(
                enemyFaith + context.FaithDelta(BattleSide.Enemy), 0, config.MaxFaith);

            // Pre-strength FAITH deltas are part of this pair's visible FAITH loss.
            int playerReportedFaithLoss = Math.Max(
                0, playerFaithLoss + (playerFaith - playerFaithBeforeLoss));
            int enemyReportedFaithLoss = Math.Max(
                0, enemyFaithLoss + (enemyFaith - enemyFaithBeforeLoss));

            ResourceChange playerChange = BattleResourceRules.Apply(
                playerHopeBeforeLoss,
                playerFaithBeforeLoss,
                0,
                -playerFaithLoss,
                config);
            ResourceChange enemyChange = BattleResourceRules.Apply(
                enemyHopeBeforeLoss,
                enemyFaithBeforeLoss,
                0,
                -enemyFaithLoss,
                config);

            return new PairResolution(
                pairNumber,
                playerCard,
                enemyCard,
                playerDefinition,
                enemyDefinition,
                context.Strength(BattleSide.Player),
                context.Strength(BattleSide.Enemy),
                outcome,
                context.ForcedWinner.HasValue,
                resultSwapped,
                playerReportedFaithLoss,
                enemyReportedFaithLoss,
                playerHope,
                playerFaith,
                enemyHope,
                enemyFaith,
                playerChange,
                enemyChange);
        }

        private static PairOutcome SwapOutcome(PairOutcome outcome)
        {
            if (outcome == PairOutcome.PlayerWin) return PairOutcome.EnemyWin;
            if (outcome == PairOutcome.EnemyWin) return PairOutcome.PlayerWin;
            return outcome;
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
