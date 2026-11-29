namespace InTheCave.Battle.Core
{
    /// <summary>整场胜负只看 HOPE。FAITH 不参与死亡判定。</summary>
    public static class BattleOutcomeRules
    {
        public static BattleOutcome Determine(int playerHope, int enemyHope)
        {
            bool playerDead = playerHope <= 0;
            bool enemyDead = enemyHope <= 0;

            if (playerDead && enemyDead) return BattleOutcome.Draw;
            if (playerDead) return BattleOutcome.EnemyWin;
            if (enemyDead) return BattleOutcome.PlayerWin;
            return BattleOutcome.None;
        }
    }
}
