using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BattleLayoutWidgets
{
    public TMP_Text EnemyName;
    public TMP_Text EnemyStats;
    public TMP_Text PlayerStats;
    public TMP_Text Round;
    public TMP_Text Message;
    public TMP_Text LogText;
    public TMP_Text InteractionsText;
    public Button ActionButton;
    public TMP_Text ActionLabel;
    public Button InspectButton;
}

/// <summary>静态战斗布局：背景、标题、资源、日志、操作按钮。</summary>
public static class BattleLayout
{
    public static BattleLayoutWidgets Build(Transform root, string enemyName, bool isFinal)
    {
        BattleLayoutWidgets widgets = new BattleLayoutWidgets();

        Image backdrop = BattleUiFactory.CreateImage(
            root, "Backdrop", BattleUiTheme.Backdrop,
            BattleUiConstants.ReferenceResolution, Vector2.zero);
        BattleUiFactory.Stretch(backdrop.rectTransform, 0f);

        BattleUiFactory.CreateText(
            root, "Title", isFinal ? "FINAL BATTLE" : "BATTLE",
            BattleUiTheme.TitleSize, BattleUiTheme.Title,
            new Vector2(700f, 50f), new Vector2(0f, 505f),
            TextAlignmentOptions.Center);

        widgets.EnemyName = BattleUiFactory.CreateText(
            root, "EnemyName", enemyName,
            BattleUiTheme.EnemyNameSize, Color.white,
            new Vector2(900f, 44f), new Vector2(0f, 455f),
            TextAlignmentOptions.Center);

        widgets.EnemyStats = BattleUiFactory.CreateText(
            root, "EnemyStats", "HOPE 2/3     FAITH 3/3",
            BattleUiTheme.StatsSize, BattleUiTheme.EnemyStats,
            new Vector2(700f, 40f), new Vector2(0f, 410f),
            TextAlignmentOptions.Center);

        widgets.Round = BattleUiFactory.CreateText(
            root, "Round", "ROUND 1  ·  TURN 1 / 3",
            BattleUiTheme.RoundSize, Color.white,
            new Vector2(700f, 40f), new Vector2(0f, 170f),
            TextAlignmentOptions.Center);

        widgets.Message = BattleUiFactory.CreateText(
            root, "Message", string.Empty,
            BattleUiTheme.MessageSize, BattleUiTheme.Message,
            new Vector2(900f, 40f), new Vector2(0f, 135f),
            TextAlignmentOptions.Center);

        widgets.PlayerStats = BattleUiFactory.CreateText(
            root, "PlayerStats", "HOPE 2/3     FAITH 3/3",
            BattleUiTheme.StatsSize, BattleUiTheme.PlayerStats,
            new Vector2(700f, 40f), new Vector2(0f, -405f),
            TextAlignmentOptions.Center);

        Image logPanel = BattleUiFactory.CreateImage(
            root, "LogPanel", BattleUiTheme.LogPanel,
            new Vector2(540f, 760f), new Vector2(640f, -40f));
        logPanel.raycastTarget = false;

        widgets.LogText = BattleUiFactory.CreateText(
            logPanel.transform, "LogText", string.Empty,
            BattleUiTheme.LogSize, Color.white,
            new Vector2(500f, 720f), Vector2.zero,
            TextAlignmentOptions.TopLeft);
        BattleUiFactory.Stretch(widgets.LogText.rectTransform, 20f);

        Image interactionPanel = BattleUiFactory.CreateImage(
            root, "InteractionPanel", BattleUiTheme.LogPanel,
            new Vector2(540f, 760f), new Vector2(-640f, -40f));
        interactionPanel.raycastTarget = false;

        widgets.InteractionsText = BattleUiFactory.CreateText(
            interactionPanel.transform, "InteractionText", "CARD INTERACTIONS",
            BattleUiTheme.LogSize, Color.white,
            new Vector2(500f, 720f), Vector2.zero,
            TextAlignmentOptions.TopLeft);
        BattleUiFactory.Stretch(widgets.InteractionsText.rectTransform, 20f);

        widgets.ActionButton = BattleUiFactory.CreateButton(
            root, "ActionButton", "MAKE A MOVE",
            new Vector2(300f, 62f), new Vector2(0f, -480f),
            out widgets.ActionLabel);

        widgets.InspectButton = BattleUiFactory.CreateButton(
            root, "InspectButton", "VIEW DECKS",
            new Vector2(240f, 54f), new Vector2(800f, 480f), out _);

        return widgets;
    }
}
