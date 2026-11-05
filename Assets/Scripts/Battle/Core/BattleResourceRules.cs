using System;

namespace InTheCave.Battle.Core
{
    public readonly struct ResourceChange
    {
        public ResourceChange(
            int hope,
            int faith,
            bool faithDepleted,
            bool faithOverflowed,
            bool faithDepletionPaid)
        {
            Hope = hope;
            Faith = faith;
            FaithDepleted = faithDepleted;
            FaithOverflowed = faithOverflowed;
            FaithDepletionPaid = faithDepletionPaid;
        }

        public int Hope { get; }
        public int Faith { get; }
        public bool FaithDepleted { get; }
        public bool FaithOverflowed { get; }
        public bool FaithDepletionPaid { get; }
    }

    /// <summary>
    /// HOPE / FAITH 归一化。
    /// FAITH 归零时：HOPE>0 则消耗 1 HOPE 并回满 FAITH；
    /// HOPE 已为 0 则无法支付，HOPE 与 FAITH 同时为 0（满足新的结束条件）。
    /// FAITH 溢出上限时：恢复 1 HOPE，溢出点数从 0 重新累计。
    /// </summary>
    public static class BattleResourceRules
    {
        public static ResourceChange Apply(
            int hope, int faith,
            int hopeDelta, int faithDelta,
            BattleConfig config)
        {
            int newHope = Clamp(hope + hopeDelta, 0, config.MaxHope);
            int newFaith = faith + faithDelta;
            bool depleted = false;
            bool overflowed = false;
            bool paid = false;

            if (newFaith <= 0)
            {
                depleted = true;
                if (newHope > 0)
                {
                    newHope -= 1;
                    newFaith = config.MaxFaith;
                    paid = true;
                }
                else
                {
                    newHope = 0;
                    newFaith = 0;
                }
            }
            else if (newFaith > config.MaxFaith)
            {
                // 超出上限的点数里，第一个点转换为 +1 HOPE，
                // 剩余点数从 0 开始重新累计。
                newFaith = newFaith - config.MaxFaith - 1;
                if (newFaith < 0) newFaith = 0;
                if (newFaith > config.MaxFaith) newFaith = config.MaxFaith;
                newHope = Math.Min(config.MaxHope, newHope + 1);
                overflowed = true;
            }

            return new ResourceChange(
                Clamp(newHope, 0, config.MaxHope), newFaith, depleted, overflowed, paid);
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
