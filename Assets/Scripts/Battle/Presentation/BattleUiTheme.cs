using UnityEngine;

/// <summary>战斗 UI 的颜色与字号。</summary>
public static class BattleUiTheme
{
    // Overlay text sits on a dark dim, so it stays light.
    public static readonly Color Title = new Color(1f, 0.93f, 0.75f);
    public static readonly Color OverlayDim = new Color(0f, 0f, 0f, 0.88f);
    public static readonly Color GameOverDim = new Color(0f, 0f, 0f, 0.92f);

    // Board text sits directly on the light board art, so it uses dark ink.
    public static readonly Color BoardText = new Color(0.12f, 0.16f, 0.26f);
    public static readonly Color BoardEnemyName = new Color(0.42f, 0.15f, 0.18f);
    public static readonly Color Message = new Color(0.42f, 0.28f, 0.06f);

    public static readonly Color Button = new Color(0.18f, 0.19f, 0.24f);
    public static readonly Color LogPanel = new Color(0.06f, 0.08f, 0.12f, 0.88f);

    // The board's resource squares and white circles are light; use dark ink.
    public static readonly Color CircleButtonText = new Color(0.12f, 0.16f, 0.26f);
    public static readonly Color FaithValue = new Color(0.62f, 0.52f, 0.08f);
    public static readonly Color HopeValue = new Color(0.68f, 0.14f, 0.18f);

    public const int EnemyNameSize = 28;
    public const int StatsSize = 44;
    public const int RoundSize = 26;
    public const int MessageSize = 20;
    public const int ButtonSize = 24;
    public const int ActionSize = 30;
    public const int EnemyStatusSize = 30;
    public const int LogSize = 18;
    public const int CardLabelSize = 22;
    public const int CardStrengthSize = 20;
    public const int CardDescriptionSize = 15;
    public const float CardDescriptionLineSpacing = -12f;
    public const int CenterStrengthSize = 180;
    public const int OverlayTitleSize = 40;
    public const int DeckBodySize = 20;
    public const int TutorialBodySize = 24;
    public const int GameOverTitleSize = 72;
    public const int GameOverDetailSize = 28;
}
