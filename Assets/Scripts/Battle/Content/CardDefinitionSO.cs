using InTheCave.Battle.Core;
using UnityEngine;

namespace InTheCave.Battle.Content
{
    /// <summary>
    /// 一张牌的“内容”配置：身份、显示名、AI 角色、卡面颜色/短描述。
    /// 具体行为仍由 Core 的规则类实现，这里只负责策划可编辑的数据。
    /// </summary>
    [CreateAssetMenu(fileName = "Card_", menuName = "Battle/Card Definition")]
    public sealed class CardDefinitionSO : ScriptableObject
    {
        [Header("Identity")]
        public CardKind kind = CardKind.Person;
        public string displayName = "CARD";

        [Header("AI")]
        public CardAiRole aiRole = CardAiRole.Safe;
        public int aiPriority = 0;

        [Header("Card Face")]
        public Color backgroundColor = Color.white;

        [TextArea(1, 3)]
        public string soloDescription = "no solo effect";

        public CardDefinition ToDefinition()
        {
            return new CardDefinition(
                kind,
                displayName,
                new CardAiProfile(aiRole, aiPriority));
        }

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = kind.ToString().ToUpperInvariant();
            }
        }
    }
}
