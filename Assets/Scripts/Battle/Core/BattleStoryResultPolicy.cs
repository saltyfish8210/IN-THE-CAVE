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
    /// 战斗结果到剧情标记的映射。Draw 维持“算失败”；None 不写任何标记，
    /// 避免异常退出被误写成失败。
    /// </summary>
    public static class BattleStoryResultPolicy
    {
        public static StoryBattleResult Resolve(BattleOutcome outcome)
        {
            switch (outcome)
            {
                case BattleOutcome.PlayerWin:
                    return new StoryBattleResult(true, true, false);
                case BattleOutcome.EnemyWin:
                    return new StoryBattleResult(true, false, true);
                case BattleOutcome.Draw:
                    return new StoryBattleResult(true, false, true);
                default:
                    return new StoryBattleResult(false, false, false);
            }
        }
    }
}
