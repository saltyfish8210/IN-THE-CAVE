using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace InTheCave.Battle.Core
{
    /// <summary>一局模拟结果。</summary>
    public sealed class SimulationResult
    {
        public SimulationResult(
            int playerHope,
            int playerFaith,
            int enemyHope,
            int enemyFaith,
            int playerResolutePlays,
            int enemyResolutePlays,
            BattleOutcome outcome,
            IReadOnlyList<PairResolution> pairs)
        {
            PlayerHope = playerHope;
            PlayerFaith = playerFaith;
            EnemyHope = enemyHope;
            EnemyFaith = enemyFaith;
            PlayerResolutePlays = playerResolutePlays;
            EnemyResolutePlays = enemyResolutePlays;
            Outcome = outcome;
            Pairs = pairs ?? new List<PairResolution>().AsReadOnly();
        }

        public int PlayerHope { get; }
        public int PlayerFaith { get; }
        public int EnemyHope { get; }
        public int EnemyFaith { get; }
        public int PlayerResolutePlays { get; }
        public int EnemyResolutePlays { get; }
        public BattleOutcome Outcome { get; }
        public IReadOnlyList<PairResolution> Pairs { get; }
        public int PairsPlayed { get { return Pairs.Count; } }
    }

    /// <summary>
    /// 用生产 PairResolutionRules 模拟一整局。AI 和测试都走这里，
    /// 保证“AI 以为的结算”和引擎实际结算完全一致。
    /// </summary>
    public static class BattleSimulation
    {
        public static SimulationResult SimulateRound(
            IReadOnlyList<CardKind> playerHand,
            IReadOnlyList<CardKind> enemyHand,
            IReadOnlyList<int> playerOrder,
            IReadOnlyList<int> enemyOrder,
            int playerHope,
            int playerFaith,
            int enemyHope,
            int enemyFaith,
            BattleConfig config,
            CardCatalog cards,
            CardEffectRegistry effects)
        {
            return SimulateRound(
                playerHand, enemyHand, playerOrder, enemyOrder,
                playerHope, playerFaith, enemyHope, enemyFaith,
                0, 0, config, cards, effects);
        }

        public static SimulationResult SimulateRound(
            IReadOnlyList<CardKind> playerHand,
            IReadOnlyList<CardKind> enemyHand,
            IReadOnlyList<int> playerOrder,
            IReadOnlyList<int> enemyOrder,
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
            if (playerHand == null) throw new ArgumentNullException(nameof(playerHand));
            if (enemyHand == null) throw new ArgumentNullException(nameof(enemyHand));
            if (config == null) throw new ArgumentNullException(nameof(config));
            if (cards == null) throw new ArgumentNullException(nameof(cards));
            if (effects == null) throw new ArgumentNullException(nameof(effects));

            BattleOrder.Validate(playerOrder, playerHand.Count, nameof(playerOrder));
            BattleOrder.Validate(enemyOrder, enemyHand.Count, nameof(enemyOrder));

            if (playerHand.Count != enemyHand.Count)
            {
                throw new ArgumentException("Both hands must have the same number of cards.");
            }

            List<PairResolution> pairs = new List<PairResolution>();
            int hopeA = playerHope;
            int faithA = playerFaith;
            int hopeB = enemyHope;
            int faithB = enemyFaith;
            int resoluteA = Math.Max(0, playerResolutePlays);
            int resoluteB = Math.Max(0, enemyResolutePlays);
            BattleOutcome outcome = BattleOutcome.None;

            for (int i = 0; i < playerHand.Count; i++)
            {
                CardKind playerCard = playerHand[playerOrder[i]];
                CardKind enemyCard = enemyHand[enemyOrder[i]];

                PairResolution pair = PairResolutionRules.Resolve(
                    i + 1,
                    playerCard,
                    enemyCard,
                    hopeA, faithA, hopeB, faithB,
                    resoluteA, resoluteB,
                    config, cards, effects);

                pairs.Add(pair);
                hopeA = pair.PlayerHopeAfter;
                faithA = pair.PlayerFaithAfter;
                hopeB = pair.EnemyHopeAfter;
                faithB = pair.EnemyFaithAfter;

                if (playerCard == CardKind.Resolute) resoluteA++;
                if (enemyCard == CardKind.Resolute) resoluteB++;

                outcome = BattleOutcomeRules.Determine(hopeA, hopeB);
                if (outcome != BattleOutcome.None)
                {
                    break;
                }
            }

            return new SimulationResult(
                hopeA, faithA, hopeB, faithB,
                resoluteA, resoluteB,
                outcome,
                new ReadOnlyCollection<PairResolution>(pairs));
        }
    }
}
