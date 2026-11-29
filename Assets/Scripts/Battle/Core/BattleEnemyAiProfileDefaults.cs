using System;
using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 目前只为 the stupid 保留特殊人格；其他敌人使用本地 AI 默认 Adaptive。
    /// 其他风格（ChildLast/Random/StrengthAscending）仍保留在代码中，供后续使用。
    /// </summary>
    public static class BattleEnemyAiProfileDefaults
    {
        private static readonly Dictionary<string, BattleEnemyAiProfile> Profiles =
            new Dictionary<string, BattleEnemyAiProfile>(StringComparer.OrdinalIgnoreCase)
            {
                {
                    "the stupid",
                    new BattleEnemyAiProfile(
                        BattleAiOrderStyle.StrengthDescending,
                        "You are The Stupid (the fool). You tend to play your cards from highest current strength to lowest; you are predictable.")
                }
            };

        public static BattleEnemyAiProfile For(string enemyId)
        {
            BattleEnemyAiProfile profile;
            if (!string.IsNullOrEmpty(enemyId) && Profiles.TryGetValue(enemyId, out profile))
            {
                return profile;
            }
            return BattleEnemyAiProfile.Adaptive;
        }
    }
}
