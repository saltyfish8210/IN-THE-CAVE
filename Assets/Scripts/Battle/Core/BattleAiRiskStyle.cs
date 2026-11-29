namespace InTheCave.Battle.Core
{
    /// <summary>Adaptive AI 的风险偏好：在“最坏情况”和“平均情况”之间加权。</summary>
    public enum BattleAiRiskStyle
    {
        /// <summary>maximin，最坏情况优先；平均破平，等价顺序随机。接近当前模型的完美解。</summary>
        Perfect = 0,
        /// <summary>maximin，最坏情况优先；等价顺序随机（默认）。</summary>
        Conservative = 1,
        /// <summary>略保守：更重视最坏情况，但允许少量平均收益。</summary>
        SlightlyConservative = 2,
        /// <summary>略激进：平均收益权重更高。</summary>
        SlightlyAggressive = 3,
        /// <summary>激进：主要看平均收益，允许较差的最坏情况。</summary>
        Aggressive = 4
    }
}
