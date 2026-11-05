using UnityEngine;

/// <summary>战斗 UI 的固定尺寸/分辨率，避免魔法数字散落。</summary>
public static class BattleUiConstants
{
    public const float ReferenceWidth = 1920f;
    public const float ReferenceHeight = 1080f;
    public const int CanvasSortingOrder = 10;
    public const int MaxLogLines = 16;

    public const float CardWidth = 150f;
    public const float CardHeight = 200f;
    public const float CardSpacing = 190f;

    public static readonly Vector2 CardSize = new Vector2(CardWidth, CardHeight);
    public static readonly Vector2 ReferenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
}
