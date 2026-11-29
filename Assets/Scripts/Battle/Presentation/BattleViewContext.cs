using System.Collections.Generic;
using InTheCave.Battle.Core;

/// <summary>创建战斗视图需要的上下文；手牌数量由 BattleConfig 决定，不再写死 3。</summary>
public sealed class BattleViewContext
{
    public BattleViewContext(
        int handSize,
        string enemyName,
        bool isFinal,
        IReadOnlyList<CardKind> playerDeck = null,
        IReadOnlyList<CardKind> enemyDeck = null,
        CardCatalog cards = null,
        CardVisualCatalog visuals = null,
        BattleConfig config = null)
    {
        HandSize = handSize;
        EnemyName = enemyName ?? string.Empty;
        IsFinal = isFinal;
        PlayerDeck = playerDeck;
        EnemyDeck = enemyDeck;
        Cards = cards ?? CardCatalog.Default;
        Visuals = visuals ?? CardVisualCatalog.Default;
        Config = config ?? BattleConfig.Default;
    }

    public int HandSize { get; }
    public string EnemyName { get; }
    public bool IsFinal { get; }
    public IReadOnlyList<CardKind> PlayerDeck { get; }
    public IReadOnlyList<CardKind> EnemyDeck { get; }
    public CardCatalog Cards { get; }
    public CardVisualCatalog Visuals { get; }
    public BattleConfig Config { get; }
}
