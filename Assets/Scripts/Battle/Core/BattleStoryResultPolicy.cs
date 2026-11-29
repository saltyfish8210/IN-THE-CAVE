namespace InTheCave.Battle.Core
{
    public readonly struct StoryBattleResult
    {
        public StoryBattleResult(bool writeFlags, bool won, bool lostOnce)
        {
            WriteFlags = writeFlags;
            Won = won;
            LostOnce = lostOnce;
        }

        public bool WriteFlags { get; }
        public bool Won { get; }
        public bool LostOnce { get; }
    }

    /// <summary>
    /// 战斗结果到剧情标记的映射。只有 PlayerWin 算“通过”；
    /// Draw 和 EnemyWin 都算失败，None 不写任何标记。
    /// </summary>
    public static class BattleStoryResultPolicy
    {
        public static bool Passes(BattleOutcome outcome)
        {
            return outcome == BattleOutcome.PlayerWin;
        }

        public static bool Fails(BattleOutcome outcome)
        {
            return outcome == BattleOutcome.EnemyWin || outcome == BattleOutcome.Draw;
        }

        public static StoryBattleResult Resolve(BattleOutcome outcome)
        {
            if (Passes(outcome))
            {
                return new StoryBattleResult(true, true, false);
            }
            if (Fails(outcome))
            {
                return new StoryBattleResult(true, false, true);
            }
            return new StoryBattleResult(false, false, false);
        }
    }
}
