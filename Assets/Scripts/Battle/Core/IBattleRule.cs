namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 所有战斗规则的最小共同契约：一个稳定的 RuleId。
    /// 日志文案、交互面板去重、校验工具都只依赖这个 ID。
    /// </summary>
    public interface IBattleRule
    {
        string RuleId { get; }
    }
}
