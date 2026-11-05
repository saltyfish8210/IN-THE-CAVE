using UnityEngine;

/// <summary>战斗 UI 的颜色与字号。</summary>
public static class BattleUiTheme
{
    public static readonly Color Backdrop = new Color(0.04f, 0.05f, 0.07f, 0.82f);
    public static readonly Color Title = new Color(1f, 0.93f, 0.75f);
    public static readonly Color EnemyStats = new Color(0.95f, 0.75f, 0.75f);
    public static readonly Color PlayerStats = new Color(0.8f, 0.95f, 0.85f);
    public static readonly Color Message = new Color(1f, 0.9f, 0.55f);
    public static readonly Color LogPanel = new Color(0f, 0f, 0f, 0.35f);
    public static readonly Color OverlayDim = new Color(0f, 0f, 0f, 0.88f);
    public static readonly Color GameOverDim = new Color(0f, 0f, 0f, 0.92f);
    public static readonly Color Button = new Color(0.18f, 0.19f, 0.24f);

    public const int TitleSize = 34;
    public const int EnemyNameSize = 30;
    public const int StatsSize = 26;
    public const int RoundSize = 26;
    public const int MessageSize = 22;
    public const int LogSize = 20;
    public const int ButtonSize = 24;
    public const int OverlayTitleSize = 40;
    public const int OverlayBodySize = 26;
    public const int GameOverTitleSize = 72;
    public const int GameOverDetailSize = 28;
}
