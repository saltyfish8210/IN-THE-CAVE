using System;

namespace InTheCave.Battle.Core
{
    /// <summary>一对牌的胜负结果（不是整场 BattleOutcome）。</summary>
    public enum PairOutcome
    {
        PlayerWin = 0,
        EnemyWin = 1,
        Tie = 2
    }

    /// <summary>一对牌的完整结算快照；引擎、AI 模拟和 UI 共用。</summary>
    public sealed class PairResolution
    {
        public PairResolution(
            int pairNumber,
            CardKind playerCard,
            CardKind enemyCard,
            CardDefinition playerDefinition,
            CardDefinition enemyDefinition,
            int playerStrength,
            int enemyStrength,
            PairOutcome outcome,
            bool forcedWinnerApplied,
            bool resultSwapped,
            int playerFaithLoss,
            int enemyFaithLoss,
            int playerHopeBefore,
            int playerFaithBefore,
            int enemyHopeBefore,
            int enemyFaithBefore,
            ResourceChange playerChange,
            ResourceChange enemyChange)
        {
            PairNumber = pairNumber;
            PlayerCard = playerCard;
            EnemyCard = enemyCard;
            PlayerDefinition = playerDefinition ?? throw new ArgumentNullException(nameof(playerDefinition));
            EnemyDefinition = enemyDefinition ?? throw new ArgumentNullException(nameof(enemyDefinition));
            PlayerStrength = playerStrength;
            EnemyStrength = enemyStrength;
            Outcome = outcome;
            ForcedWinnerApplied = forcedWinnerApplied;
            ResultSwapped = resultSwapped;
            PlayerFaithLoss = Math.Max(0, playerFaithLoss);
            EnemyFaithLoss = Math.Max(0, enemyFaithLoss);
            PlayerHopeBefore = playerHopeBefore;
            PlayerFaithBefore = playerFaithBefore;
            EnemyHopeBefore = enemyHopeBefore;
            EnemyFaithBefore = enemyFaithBefore;
            PlayerChange = playerChange;
            EnemyChange = enemyChange;
        }

        public int PairNumber { get; }
        public CardKind PlayerCard { get; }
        public CardKind EnemyCard { get; }
        public CardDefinition PlayerDefinition { get; }
        public CardDefinition EnemyDefinition { get; }
        public int PlayerStrength { get; }
        public int EnemyStrength { get; }
        public PairOutcome Outcome { get; }
        public bool ForcedWinnerApplied { get; }
        public bool ResultSwapped { get; }
        public int PlayerFaithLoss { get; }
        public int EnemyFaithLoss { get; }

        public int PlayerHopeBefore { get; }
        public int PlayerFaithBefore { get; }
        public int EnemyHopeBefore { get; }
        public int EnemyFaithBefore { get; }

        public ResourceChange PlayerChange { get; }
        public ResourceChange EnemyChange { get; }

        public int PlayerHopeAfter { get { return PlayerChange.Hope; } }
        public int PlayerFaithAfter { get { return PlayerChange.Faith; } }
        public int EnemyHopeAfter { get { return EnemyChange.Hope; } }
        public int EnemyFaithAfter { get { return EnemyChange.Faith; } }
    }
}
