using System;

namespace InTheCave.Battle.Core
{
    /// <summary>一张牌的元数据。具体行为由 CardEffectCatalog 的规则提供。</summary>
    public sealed class CardDefinition
    {
        public CardDefinition(CardKind kind, string displayName, CardAiProfile aiProfile)
        {
            if (string.IsNullOrEmpty(displayName))
            {
                throw new ArgumentException("Display name is required.", nameof(displayName));
            }

            Kind = kind;
            DisplayName = displayName;
            AiProfile = aiProfile ?? new CardAiProfile(CardAiRole.Safe);
        }

        public CardKind Kind { get; }
        public string DisplayName { get; }
        public CardAiProfile AiProfile { get; }
    }
}
