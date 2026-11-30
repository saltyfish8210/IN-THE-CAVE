using UnityEngine;

/// <summary>战斗 UI 的固定尺寸/分辨率，避免魔法数字散落。</summary>
public static class BattleUiConstants
{
    public const float ReferenceWidth = 1920f;
    public const float ReferenceHeight = 1080f;
    public const int CanvasSortingOrder = 10;
    public const int MaxLogLines = 16;

    public const float CardWidth = 150f;
    public const float CardHeight = 190f;
    public const float CardSpacing = 190f;

    public static readonly Vector2 CardSize = new Vector2(CardWidth, CardHeight);
    public static readonly Vector2 ReferenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);

    // The board sprite is 256x144 and is displayed 1:1 across the 1920x1080 reference:
    //   ui x = boardX * 7.5 - 960,  ui y = 540 - boardY * 7.5
    // These points are measured from Assets/Pictures/background/board.aseprite.
    public static readonly Vector2 PlayerHandCenter = new Vector2(-304f, -443f);
    public static readonly Vector2 EnemyHandCenter = new Vector2(304f, 435f);

    // The resource boxes live on the board's text layer, which has a (2,18)
    // pixel offset inside the 256x144 sprite; these points already include it.
    public static readonly Vector2 PlayerFaithBox = new Vector2(-656f, -236f);
    public static readonly Vector2 PlayerHopeBox = new Vector2(-656f, -356f);
    public static readonly Vector2 EnemyHopeBox = new Vector2(652f, 364f);
    public static readonly Vector2 EnemyFaithBox = new Vector2(652f, 244f);
    public static readonly Vector2 StatBoxSize = new Vector2(82f, 90f);
    public const float StatTextYOffset = -4f;

    // The middle of the three painted card slots beside each white circle.
    public static readonly Vector2 PlayerRevealSlot = new Vector2(521f, -86f);
    public static readonly Vector2 EnemyRevealSlot = new Vector2(-529f, 94f);
    public static readonly Vector2 RevealCardSize = new Vector2(150f, 270f);

    public static readonly Vector2 PlayerActionCircle = new Vector2(769f, -349f);
    public static readonly Vector2 EnemyStatusCircle = new Vector2(-784f, 356f);
    public static readonly Vector2 CircleSize = new Vector2(220f, 220f);
}
