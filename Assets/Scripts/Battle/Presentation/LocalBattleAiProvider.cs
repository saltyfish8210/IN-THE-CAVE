using System;
using InTheCave.Battle.Core;

/// <summary>本地确定性 AI，永远可用；DeepSeek 失败时也回退到它。</summary>
public sealed class LocalBattleAiProvider : IBattleDecisionProvider
{
    private readonly CardCatalog _cards;

    public LocalBattleAiProvider(CardCatalog cards = null)
    {
        _cards = cards ?? CardCatalog.Default;
    }

    public string DisplayName
    {
        get { return "Local"; }
    }

    /// <summary>本地 AI 不需要运行期提示。</summary>
    public event Action<string> Notice
    {
        add { }
        remove { }
    }

    public void RequestCardDecision(
        BattleAiView publicView,
        BattleDecisionContext context,
        Action<int> onDecided)
    {
        onDecided(BattleAi.ChooseCardIndex(publicView, _cards));
    }
}
