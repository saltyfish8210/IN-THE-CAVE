using System;

namespace InTheCave.Battle.Core
{
    /// <summary>按当前资源计算一张牌在“这一对”的强度。</summary>
    public static class CardStrengthEvaluator
    {
        public static int Evaluate(CardDefinition definition, int hope, int faith)
        {
            if (definition == null) throw new ArgumentNullException(nameof(definition));

            int baseStrength;
            switch (definition.StrengthSource)
            {
                case CardStrengthSource.CurrentHope:
                    baseStrength = hope;
                    break;
                case CardStrengthSource.CurrentFaith:
                    baseStrength = faith;
                    break;
                default:
                    baseStrength = definition.ConstantStrength;
                    break;
            }

            return Math.Max(0, baseStrength + definition.StrengthBonus);
        }
    }
}
