using System;

/// <summary>场景名常量，避免 "CardBattle"/"cardbattle" 的字符串散落。</summary>
public static class SceneNames
{
    public const string Start = "start";
    public const string Map = "map";
    public const string CardBattle = "cardbattle";

    public static bool IsBattleScene(string sceneName)
    {
        return string.Equals(sceneName, CardBattle, StringComparison.OrdinalIgnoreCase);
    }
}
