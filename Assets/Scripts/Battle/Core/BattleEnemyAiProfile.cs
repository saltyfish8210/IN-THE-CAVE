namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 单个敌人的 AI 人格：本地 AI 使用的顺序风格 + 给 DeepSeek 的人格提示。
    /// 本地风格会实际影响选序；DeepSeek 的人格只作为 prompt 倾向。
    /// </summary>
    public sealed class BattleEnemyAiProfile
    {
        public BattleEnemyAiProfile(
            BattleAiOrderStyle orderStyle,
            string personalityPrompt,
            BattleAiRiskStyle riskStyle = BattleAiRiskStyle.Conservative)
        {
            OrderStyle = orderStyle;
            PersonalityPrompt = personalityPrompt ?? string.Empty;
            RiskStyle = riskStyle;
        }

        public BattleAiOrderStyle OrderStyle { get; }
        public string PersonalityPrompt { get; }
        public BattleAiRiskStyle RiskStyle { get; }

        public static BattleEnemyAiProfile Adaptive { get; } =
            new BattleEnemyAiProfile(
                BattleAiOrderStyle.Adaptive, string.Empty, BattleAiRiskStyle.Conservative);
    }
}
