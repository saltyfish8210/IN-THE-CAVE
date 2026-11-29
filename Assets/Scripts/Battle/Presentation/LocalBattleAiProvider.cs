using System;
using System.Collections.Generic;
using InTheCave.Battle.Core;

/// <summary>本地顺序 AI：同步返回 BattleAi.ChooseOrder 的结果。</summary>
public sealed class LocalBattleAiProvider : IBattleDecisionProvider
{
    private readonly CardCatalog _cards;
    private readonly BattleConfig _config;
    private readonly CardEffectRegistry _effects;
    private readonly BattleRng _rng;
    private readonly BattleEnemyAiProfile _profile;

    public LocalBattleAiProvider(
        CardCatalog cards = null,
        BattleConfig config = null,
        CardEffectRegistry effects = null,
        int seed = 0,
        BattleEnemyAiProfile profile = null)
    {
        _cards = cards ?? CardCatalog.Default;
        _config = config ?? BattleConfig.Default;
        _effects = effects ?? CardEffectRegistry.Default;
        _rng = seed == 0 ? null : new BattleRng(unchecked((ulong)(uint)seed));
        _profile = profile;
    }

    public string DisplayName { get { return "Local"; } }

    public event Action<string> Notice
    {
        add { }
        remove { }
    }

    public void RequestOrderDecision(
        BattleAiView publicView,
        BattleOrderContext context,
        Action<IReadOnlyList<int>> onDecided)
    {
        IReadOnlyList<int> order = BattleAi.ChooseOrder(
            publicView, _config, _cards, _effects, _rng, _profile);
        if (onDecided != null) onDecided(order);
    }
}
