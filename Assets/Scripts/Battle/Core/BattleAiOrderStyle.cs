namespace InTheCave.Battle.Core
{
    /// <summary>本地 AI 的顺序风格。数值会序列化到敌人 SO，只能追加。</summary>
    public enum BattleAiOrderStyle
    {
        Adaptive = 0,
        StrengthDescending = 1,
        StrengthAscending = 2,
        ChildLast = 3,
        Random = 4
    }
}
