using System;

/// <summary>
/// 进入战斗时由地图 NPC 写入、BattleBootstrap 读取的轻量上下文。
/// 放在 GameState（DontDestroyOnLoad）里，保证跨场景可用。
/// </summary>
[Serializable]
public class BattleRequest
{
    // 默认留空：Unity 反序列化 [Serializable] 类时会把 null 变成默认实例，
    // 用空字符串表示“没有战斗请求”。
    public string EnemyName = "";
    public bool IsFinal = false;

    public string EnemyId = "";
    public int Seed = 0;

    public BattleRequest()
    {
    }

    public BattleRequest(string enemyName, string enemyId, bool isFinal, int seed)
    {
        EnemyName = enemyName ?? string.Empty;
        EnemyId = enemyId ?? string.Empty;
        IsFinal = isFinal;
        Seed = seed;
    }
}
