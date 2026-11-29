using System;
using System.Collections.Generic;
using InTheCave.Battle.Core;

public interface IBattleDecisionProvider
{
    string DisplayName { get; }
    event Action<string> Notice;

    void RequestOrderDecision(
        BattleAiView publicView,
        BattleOrderContext context,
        Action<IReadOnlyList<int>> onDecided);
}
