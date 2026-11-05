namespace InTheCave.Battle.Core
{
    /// <summary>本地 AI 的卡牌角色。新增卡牌只需指定角色，不必改 AI 核心分支。</summary>
    public enum CardAiRole
    {
        Bad = 0,
        Safe = 1,
        Disruptor = 2,
        Aggressive = 3,
        CounterPerson = 4
    }

    public sealed class CardAiProfile
    {
        public CardAiProfile(CardAiRole role, int priority = 0)
        {
            Role = role;
            Priority = priority;
        }

        public CardAiRole Role { get; }
        public int Priority { get; }
    }
}
