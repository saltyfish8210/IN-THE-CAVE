using System;
using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 敌人 AI 默认人格。the stupid 用固定排序；其他敌人用 Adaptive，
    /// 通过 RiskStyle 表达“略激进 / 激进 / 略保守 / 接近完美”的差别。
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
                        "You are The Stupid (the fool). You tend to play your cards from highest current strength to lowest; you are predictable.",
                        BattleAiRiskStyle.Conservative)
                },
                {
                    "the little",
                    new BattleEnemyAiProfile(
                        BattleAiOrderStyle.Adaptive,
                        string.Empty,
                        BattleAiRiskStyle.SlightlyAggressive)
                },
                {
                    "the lost",
                    new BattleEnemyAiProfile(
                        BattleAiOrderStyle.Adaptive,
                        string.Empty,
                        BattleAiRiskStyle.Aggressive)
                },
                {
                    "the sorrowful",
                    new BattleEnemyAiProfile(
                        BattleAiOrderStyle.Adaptive,
                        string.Empty,
                        BattleAiRiskStyle.SlightlyConservative)
                },
                {
                    "leader",
                    new BattleEnemyAiProfile(
                        BattleAiOrderStyle.Adaptive,
                        string.Empty,
                        BattleAiRiskStyle.Perfect)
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
