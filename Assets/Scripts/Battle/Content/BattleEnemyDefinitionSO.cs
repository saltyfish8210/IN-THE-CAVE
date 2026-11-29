using InTheCave.Battle.Core;
using UnityEngine;

namespace InTheCave.Battle.Content
{
    /// <summary>某个敌人的牌组配置。Core 保持无 UnityEngine 依赖，SO 只负责给策划编辑。</summary>
    [CreateAssetMenu(fileName = "Enemy_", menuName = "Battle/Enemy Definition")]
    public sealed class BattleEnemyDefinitionSO : ScriptableObject
    {
        public string enemyId = "enemy";
        public string displayName = "Enemy";
        public CardKind[] deck = new CardKind[0];
        [Tooltip("可选：与该敌人战斗时玩家使用的特殊牌组；留空则用默认玩家牌组。")]
        public CardKind[] playerDeck = new CardKind[0];

        [Header("AI Personality")]
        public BattleAiOrderStyle aiOrderStyle = BattleAiOrderStyle.Adaptive;
        [TextArea(2, 4)]
        public string personalityPrompt = "";
        [Tooltip("未配置时 BattleEnemyDefinition 会按 enemyId 回退到内置 AI 人格。")]
        public bool aiProfileConfigured = false;

        public BattleEnemyDefinition ToDefinition()
        {
            BattleEnemyAiProfile aiProfile = aiProfileConfigured
                ? new BattleEnemyAiProfile(aiOrderStyle, personalityPrompt)
                : null;

            return new BattleEnemyDefinition(
                enemyId,
                displayName,
                deck,
                playerDeck != null && playerDeck.Length > 0 ? playerDeck : null,
                aiProfile);
        }
    }
}
