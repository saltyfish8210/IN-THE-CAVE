using System;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 一张牌的全部规则元数据：强度来源、效果、是否佛像类、是否占位。
    /// 具体效果行为由 CardEffectRegistry 中的规则类提供。
    /// </summary>
    public sealed class CardDefinition
    {
        public CardDefinition(
            CardKind kind,
            string displayName,
            CardStrengthSource strengthSource,
            int constantStrength,
            CardEffectKind effect,
            int effectMagnitude,
            bool isBuddhaClass,
            bool isPlaceholder,
            string effectDescription,
            int strengthBonus = 0,
            int effectMagnitude2 = 0)
        {
            if (string.IsNullOrEmpty(displayName))
            {
                throw new ArgumentException("Display name is required.", nameof(displayName));
            }

            Kind = kind;
            DisplayName = displayName;
            StrengthSource = strengthSource;
            ConstantStrength = Math.Max(0, constantStrength);
            StrengthBonus = Math.Max(0, strengthBonus);
            Effect = effect;
            EffectMagnitude = Math.Max(0, effectMagnitude);
            EffectMagnitude2 = Math.Max(0, effectMagnitude2);
            IsBuddhaClass = isBuddhaClass;
            IsPlaceholder = isPlaceholder;
            EffectDescription = effectDescription ?? string.Empty;
        }

        public CardKind Kind { get; }
        public string DisplayName { get; }
        public CardStrengthSource StrengthSource { get; }
        public int ConstantStrength { get; }
        public int StrengthBonus { get; }
        public CardEffectKind Effect { get; }
        public int EffectMagnitude { get; }
        public int EffectMagnitude2 { get; }
        public bool IsBuddhaClass { get; }
        public bool IsPlaceholder { get; }
        public string EffectDescription { get; }

        /// <summary>人类可读的强度规则，例如 "current HOPE + 1" / "2"。</summary>
        public string StrengthDescription
        {
            get
            {
                switch (StrengthSource)
                {
                    case CardStrengthSource.CurrentHope:
                        return BonusText("current HOPE");
                    case CardStrengthSource.CurrentFaith:
                        return BonusText("current FAITH");
                    default:
                        return (ConstantStrength + StrengthBonus).ToString();
                }
            }
        }

        private string BonusText(string baseText)
        {
            return StrengthBonus > 0 ? baseText + " + " + StrengthBonus : baseText;
        }
    }
}
