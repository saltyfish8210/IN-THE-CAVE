using System;
using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>卡牌目录完整性校验：10 种牌、强度源、效果注册。</summary>
    public static class BattleCatalogValidator
    {
        public static IReadOnlyList<string> Validate(
            CardCatalog cards,
            CardEffectRegistry effects)
        {
            List<string> issues = new List<string>();

            if (cards == null)
            {
                issues.Add("CardCatalog is null.");
                return issues;
            }
            if (effects == null)
            {
                issues.Add("CardEffectRegistry is null.");
                return issues;
            }

            foreach (CardKind kind in Enum.GetValues(typeof(CardKind)))
            {
                CardDefinition definition;
                if (!cards.TryGet(kind, out definition))
                {
                    issues.Add("Missing card definition: " + kind + ".");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(definition.DisplayName))
                {
                    issues.Add("Card " + kind + " has an empty display name.");
                }

                if (!effects.Contains(definition.Effect))
                {
                    issues.Add("Card " + kind + " uses unregistered effect " + definition.Effect + ".");
                }

                if (definition.StrengthSource == CardStrengthSource.Constant
                    && definition.ConstantStrength < 0)
                {
                    issues.Add("Card " + kind + " has negative constant strength.");
                }
            }

            return issues;
        }
    }
}
