using InTheCave.Battle.Core;

/// <summary>BattleRequest 解析后的最终战斗配置。</summary>
public sealed class BattleSetup
{
    public string EnemyName;
    public string EnemyId;
    public bool IsFinal;
    public bool StoryMode;
    public int Seed;
    public CardKind[] PlayerDeck;
    public CardKind[] EnemyDeck;
    public BattleEnemyAiProfile EnemyAiProfile;
}
