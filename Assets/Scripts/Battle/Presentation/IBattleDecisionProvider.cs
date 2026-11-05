using System;
using InTheCave.Battle.Core;

/// <summary>敌人决策来源。本地 AI 同步回调；DeepSeek 异步回调。</summary>
public interface IBattleDecisionProvider
{
    /// <summary>战斗日志里展示的 AI 来源，例如 "DeepSeek (connected)"。</summary>
    string DisplayName { get; }

    /// <summary>运行期提示（例如远程 AI 失败回退到本地），由流程层写入战斗日志。</summary>
    event Action<string> Notice;

    void RequestCardDecision(
        BattleAiView publicView,
        BattleDecisionContext context,
        Action<int> onDecided);
}
