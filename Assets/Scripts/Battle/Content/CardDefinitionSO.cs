using InTheCave.Battle.Core;
using UnityEngine;

namespace InTheCave.Battle.Content
{
    /// <summary>
    /// 一张牌的可编辑内容：身份、显示名、强度/效果规则、佛像类/占位标记、卡面颜色。
    /// 效果行为仍由 Core 的 CardEffectRegistry 提供；这里只选 CardEffectKind。
    /// </summary>
    [CreateAssetMenu(fileName = "Card_", menuName = "Battle/Card Definition")]
    public sealed class CardDefinitionSO : ScriptableObject
    {
        [Header("Identity")]
        public CardKind kind = CardKind.Person;
        public string displayName = "CARD";

        [Header("Rules")]
        public CardStrengthSource strengthSource = CardStrengthSource.Constant;
        public int constantStrength = 2;
        public int strengthBonus = 0;
        public CardEffectKind effectKind = CardEffectKind.None;
        public int effectMagnitude = 0;
        public int effectMagnitude2 = 0;
        public bool isBuddhaClass = false;
        public bool isPlaceholder = false;

        [TextArea(1, 3)]
        public string effectDescription = "none";

        [Header("Card Face")]
        public Color backgroundColor = Color.white;

        [Tooltip("旧资产迁移用。false 时 ToDefinition() 用 CardDefinitionDefaults 的规则。")]
        public bool behaviorConfigured = false;

        public CardDefinition ToDefinition()
        {
            if (!behaviorConfigured)
            {
                return CardDefinitionDefaults.For(kind);
            }

            return new CardDefinition(
                kind,
                displayName,
                strengthSource,
                constantStrength,
                effectKind,
                effectMagnitude,
                isBuddhaClass,
                isPlaceholder,
                effectDescription,
                strengthBonus,
                effectMagnitude2);
        }

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = CardDefinitionDefaults.For(kind).DisplayName;
            }
        }
    }
}
