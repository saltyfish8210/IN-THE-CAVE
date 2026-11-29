using System;

namespace InTheCave.Battle.Core
{
    public readonly struct ResourceChange
    {
        public ResourceChange(
            int hope,
            int faith,
            bool faithDepleted,
            bool faithDepletionPaid)
        {
            Hope = hope;
            Faith = faith;
            FaithDepleted = faithDepleted;
            FaithDepletionPaid = faithDepletionPaid;
        }

        public int Hope { get; }
        public int Faith { get; }
        public bool FaithDepleted { get; }
        public bool FaithDepletionPaid { get; }
    }

    /// <summary>
    /// HOPE/FAITH 归一化。新规则：上限 5；没有 FAITH 溢出/增加；
    /// FAITH ≤0 时消耗 1 HOPE 并回满 FAITH；HOPE ≤0 即死亡（由 BattleOutcomeRules 判定）。
    /// </summary>
    public static class BattleResourceRules
    {
        public static ResourceChange Apply(
            int hope,
            int faith,
            int hopeDelta,
            int faithDelta,
            BattleConfig config)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));

            int newHope = Clamp(hope + hopeDelta, 0, config.MaxHope);
            int newFaith = faith + faithDelta;

            // 规则上不会出现 FAITH 正增长；防御性 clamp，不做 HOPE 转换。
            if (newFaith > config.MaxFaith)
            {
                newFaith = config.MaxFaith;
            }

            bool depleted = false;
            bool paid = false;

            if (newFaith <= 0)
            {
                depleted = true;
                if (newHope > 0)
                {
                    newHope = Clamp(newHope - config.FaithDepletionHopeCost, 0, config.MaxHope);
                    newFaith = config.MaxFaith;
                    paid = true;
                }
                else
                {
                    newHope = 0;
                    newFaith = 0;
                }
            }

            return new ResourceChange(newHope, newFaith, depleted, paid);
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
