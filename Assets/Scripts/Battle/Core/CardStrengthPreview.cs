using System;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 卡面/UI 使用的“当前环境下强度”预览。包含只在强度前生效、会影响自身强度的效果：
    /// 巨佛的 +FAITH、坚定的历史打出次数。AI 的正式结算仍以 PairResolutionRules 为准。
    /// </summary>
    public static class CardStrengthPreview
    {
        public static int Evaluate(
            CardDefinition definition,
            int hope,
            int faith,
            int maxFaith,
            int resolutePlays)
        {
            if (definition == null) throw new ArgumentNullException(nameof(definition));

            int effectiveFaith = faith;
            if (definition.Effect == CardEffectKind.GiantBuddhaFaithBeforeStrength)
            {
                effectiveFaith = Math.Min(maxFaith, faith + definition.EffectMagnitude);
            }

            int baseStrength;
            switch (definition.StrengthSource)
            {
                case CardStrengthSource.CurrentHope:
                    baseStrength = hope;
                    break;
                case CardStrengthSource.CurrentFaith:
                    baseStrength = effectiveFaith;
                    break;
                default:
                    baseStrength = definition.ConstantStrength;
                    break;
            }

            int bonus = definition.StrengthBonus;
            if (definition.Effect == CardEffectKind.Resolute)
            {
                bonus += definition.EffectMagnitude * Math.Max(0, resolutePlays);
            }

            return Math.Max(0, baseStrength + bonus);
        }

        /// <summary>卡面中间显示的公式文案（不含实际数值）。</summary>
        public static string Describe(CardDefinition definition)
        {
            if (definition == null) throw new ArgumentNullException(nameof(definition));

            switch (definition.Effect)
            {
                case CardEffectKind.GiantBuddhaFaithBeforeStrength:
                    return definition.StrengthDescription + " + " + definition.EffectMagnitude;
                case CardEffectKind.Resolute:
                    return definition.ConstantStrength + " + " + definition.EffectMagnitude
                           + " per previous play";
                default:
                    return definition.StrengthDescription;
            }
        }
    }
}
