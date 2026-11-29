using System;
using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 本地 AI：枚举自己的 6 种顺序 × 对手 6 种顺序，用生产模拟器逐对推演，
    /// 采用 maximin（先避免最坏结果，再用平均值破平），最后在近似等价顺序中随机化。
    /// </summary>
    public static class BattleAi
    {
        private const double WinScore = 1000000.0;
        private const double LoseScore = -1000000.0;
        private const double DrawScore = -500000.0;
        private const double TieEpsilon = 0.0001;

        public static IReadOnlyList<int> ChooseOrder(
            BattleAiView view,
            BattleConfig config,
            CardCatalog cards,
            CardEffectRegistry effects = null,
            BattleRng rng = null,
            BattleEnemyAiProfile profile = null)
        {
            if (view == null) throw new ArgumentNullException(nameof(view));
            if (config == null) throw new ArgumentNullException(nameof(config));
            if (cards == null) throw new ArgumentNullException(nameof(cards));

            CardEffectRegistry registry = effects ?? CardEffectRegistry.Default;
            int count = view.OwnHand.Count;
            if (count == 0) return new List<int>().AsReadOnly();
            if (view.OpponentHand.Count != count)
            {
                throw new ArgumentException("Both hands must contain the same number of cards.");
            }

            BattleAiOrderStyle style = profile == null
                ? BattleAiOrderStyle.Adaptive
                : profile.OrderStyle;

            if (style != BattleAiOrderStyle.Adaptive)
            {
                return ChooseStyledOrder(view, cards, style, rng);
            }

            IReadOnlyList<int[]> ownOrders = BattleOrder.EnumeratePermutations(count);
            IReadOnlyList<int[]> opponentOrders = BattleOrder.EnumeratePermutations(count);

            BattleAiRiskStyle riskStyle = profile == null
                ? BattleAiRiskStyle.Conservative
                : profile.RiskStyle;

            double bestRank = double.NegativeInfinity;
            double bestAverage = double.NegativeInfinity;
            List<int[]> bestOrders = new List<int[]>();

            foreach (int[] ownOrder in ownOrders)
            {
                double worst = double.PositiveInfinity;
                double total = 0.0;

                foreach (int[] opponentOrder in opponentOrders)
                {
                    SimulationResult result = BattleSimulation.SimulateRound(
                        view.OwnHand,
                        view.OpponentHand,
                        ownOrder,
                        opponentOrder,
                        view.OwnHope,
                        view.OwnFaith,
                        view.OpponentHope,
                        view.OpponentFaith,
                        view.OwnResolutePlays,
                        view.OpponentResolutePlays,
                        config,
                        cards,
                        registry);

                    double score = Score(result);
                    if (score < worst) worst = score;
                    total += score;
                }

                double average = total / opponentOrders.Count;
                double rank = Rank(worst, average, riskStyle);

                if (rank > bestRank + TieEpsilon ||
                    (Math.Abs(rank - bestRank) <= TieEpsilon && average > bestAverage + TieEpsilon))
                {
                    bestRank = rank;
                    bestAverage = average;
                    bestOrders.Clear();
                    bestOrders.Add(ownOrder);
                }
                else if (Math.Abs(rank - bestRank) <= TieEpsilon &&
                         Math.Abs(average - bestAverage) <= TieEpsilon)
                {
                    bestOrders.Add(ownOrder);
                }
            }

            int[] chosen = bestOrders[0];
            if (rng != null && bestOrders.Count > 1)
            {
                chosen = bestOrders[rng.NextInt(bestOrders.Count)];
            }

            return new List<int>(chosen).AsReadOnly();
        }

        private static double Rank(
            double worst,
            double average,
            BattleAiRiskStyle riskStyle)
        {
            switch (riskStyle)
            {
                case BattleAiRiskStyle.SlightlyConservative:
                    return worst * 0.8 + average * 0.2;
                case BattleAiRiskStyle.SlightlyAggressive:
                    return worst * 0.4 + average * 0.6;
                case BattleAiRiskStyle.Aggressive:
                    return worst * 0.1 + average * 0.9;
                default:
                    return worst;
            }
        }

        private static IReadOnlyList<int> ChooseStyledOrder(
            BattleAiView view,
            CardCatalog cards,
            BattleAiOrderStyle style,
            BattleRng rng)
        {
            int count = view.OwnHand.Count;
            List<int> indices = new List<int>(count);
            for (int i = 0; i < count; i++) indices.Add(i);

            switch (style)
            {
                case BattleAiOrderStyle.StrengthDescending:
                    indices.Sort((a, b) => CompareStrength(view, cards, a, b, true));
                    break;
                case BattleAiOrderStyle.StrengthAscending:
                    indices.Sort((a, b) => CompareStrength(view, cards, a, b, false));
                    break;
                case BattleAiOrderStyle.ChildLast:
                    indices = BuildChildLastOrder(view, cards, indices);
                    break;
                case BattleAiOrderStyle.Random:
                    if (rng == null)
                    {
                        rng = new BattleRng(unchecked((ulong)(0x9E3779B9u + (uint)view.RoundNumber)));
                    }
                    for (int i = indices.Count - 1; i > 0; i--)
                    {
                        int j = rng.NextInt(i + 1);
                        int tmp = indices[i];
                        indices[i] = indices[j];
                        indices[j] = tmp;
                    }
                    break;
            }

            return indices.AsReadOnly();
        }

        private static List<int> BuildChildLastOrder(
            BattleAiView view,
            CardCatalog cards,
            List<int> indices)
        {
            List<int> nonChild = new List<int>();
            List<int> child = new List<int>();

            foreach (int index in indices)
            {
                if (view.OwnHand[index] == CardKind.Child) child.Add(index);
                else nonChild.Add(index);
            }

            nonChild.Sort((a, b) => CompareStrength(view, cards, a, b, true));
            child.Sort((a, b) => CompareStrength(view, cards, a, b, true));
            nonChild.AddRange(child);
            return nonChild;
        }

        private static int CompareStrength(
            BattleAiView view,
            CardCatalog cards,
            int a,
            int b,
            bool descending)
        {
            int strengthA = StrengthOf(view, cards, view.OwnHand[a]);
            int strengthB = StrengthOf(view, cards, view.OwnHand[b]);

            if (strengthA != strengthB)
            {
                return descending
                    ? strengthB.CompareTo(strengthA)
                    : strengthA.CompareTo(strengthB);
            }
            return a.CompareTo(b);
        }

        private static int StrengthOf(BattleAiView view, CardCatalog cards, CardKind kind)
        {
            return CardStrengthEvaluator.Evaluate(
                cards.Get(kind), view.OwnHope, view.OwnFaith);
        }

        private static double Score(SimulationResult result)
        {
            if (result.Outcome == BattleOutcome.PlayerWin) return WinScore;
            if (result.Outcome == BattleOutcome.EnemyWin) return LoseScore;
            if (result.Outcome == BattleOutcome.Draw) return DrawScore;

            double own = result.PlayerHope * 5.0 + result.PlayerFaith;
            double opponent = result.EnemyHope * 5.0 + result.EnemyFaith;
            return own - opponent;
        }
    }
}
