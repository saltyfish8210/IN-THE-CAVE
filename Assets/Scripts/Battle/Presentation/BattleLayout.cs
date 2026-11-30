using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BattleLayoutWidgets
{
    public TMP_Text EnemyName;
    public TMP_Text EnemyHope;
    public TMP_Text EnemyFaith;
    public TMP_Text PlayerHope;
    public TMP_Text PlayerFaith;
    public TMP_Text Round;
    public TMP_Text Message;
    public TMP_Text LogText;
    public TMP_Text ReferenceText;
    public TMP_Text EnemyStatus;
    public Button ActionButton;
    public TMP_Text ActionLabel;
    public Button InspectButton;
    public GameObject LogPanel;
    public GameObject ReferencePanel;
}

/// <summary>
/// Static battle layout built on top of the board art.
/// HOPE/FAITH sit in the board's four resource squares; each hand sits in its
/// frame; LOCK ORDER / CONTINUE sits in the bottom-right white circle.
/// The reference and log panels are hidden by default and toggled with R / L.
/// </summary>
public static class BattleLayout
{
    private static readonly Vector2 PanelSize = new Vector2(540f, 400f);

    public static BattleLayoutWidgets Build(Transform root, string enemyName)
    {
        BattleLayoutWidgets widgets = new BattleLayoutWidgets();

        // No full-screen backdrop and no title: the board sprite is the UI.

        widgets.EnemyName = BattleUiFactory.CreateText(
            root, "EnemyName", enemyName,
            BattleUiTheme.EnemyNameSize, BattleUiTheme.BoardEnemyName,
            new Vector2(500f, 34f), new Vector2(0f, 290f),
            TextAlignmentOptions.Center);

        widgets.EnemyHope = CreateStat(
            root, "EnemyHope", BattleUiConstants.EnemyHopeBox, BattleUiTheme.HopeValue);
        widgets.EnemyFaith = CreateStat(
            root, "EnemyFaith", BattleUiConstants.EnemyFaithBox, BattleUiTheme.FaithValue);
        widgets.PlayerFaith = CreateStat(
            root, "PlayerFaith", BattleUiConstants.PlayerFaithBox, BattleUiTheme.FaithValue);
        widgets.PlayerHope = CreateStat(
            root, "PlayerHope", BattleUiConstants.PlayerHopeBox, BattleUiTheme.HopeValue);

        widgets.Round = BattleUiFactory.CreateText(
            root, "Round", "第 1 局 · 第 1/3 对",
            BattleUiTheme.RoundSize, BattleUiTheme.BoardText,
            new Vector2(700f, 32f), new Vector2(0f, 250f),
            TextAlignmentOptions.Center);

        widgets.Message = BattleUiFactory.CreateText(
            root, "Message", string.Empty,
            BattleUiTheme.MessageSize, BattleUiTheme.Message,
            new Vector2(700f, 90f), new Vector2(0f, 185f),
            TextAlignmentOptions.Center);

        widgets.LogPanel = CreatePanel(
            root, "LogPanel", new Vector2(640f, -10f),
            "战斗记录", out widgets.LogText);
        widgets.ReferencePanel = CreatePanel(
            root, "ReferencePanel", new Vector2(-640f, -10f),
            "卡牌强度与效果", out widgets.ReferenceText);

        widgets.EnemyStatus = BattleUiFactory.CreateText(
            root, "EnemyStatus", "对手",
            BattleUiTheme.EnemyStatusSize, BattleUiTheme.CircleButtonText,
            BattleUiConstants.CircleSize, BattleUiConstants.EnemyStatusCircle,
            TextAlignmentOptions.Center);

        // The white circle is painted on the board; keep the button background
        // transparent so the circle itself reads as the button.
        widgets.ActionButton = BattleUiFactory.CreateButton(
            root, "ActionButton", "锁定\n顺序",
            BattleUiConstants.CircleSize, BattleUiConstants.PlayerActionCircle,
            out widgets.ActionLabel);
        Image actionImage = widgets.ActionButton.GetComponent<Image>();
        if (actionImage != null)
        {
            actionImage.color = new Color(1f, 1f, 1f, 0f);
        }
        widgets.ActionLabel.color = BattleUiTheme.CircleButtonText;
        widgets.ActionLabel.fontSize = BattleUiTheme.ActionSize;

        widgets.InspectButton = BattleUiFactory.CreateButton(
            root, "InspectButton", "查看牌组",
            new Vector2(200f, 44f), new Vector2(820f, 470f), out _);

        return widgets;
    }

    private static TMP_Text CreateStat(
        Transform root, string name, Vector2 anchoredPos, Color color)
    {
        // TMP centers the line box, not the glyph; nudge the digit down so the
        // visible number sits in the painted box's center.
        Vector2 centered = anchoredPos + new Vector2(0f, BattleUiConstants.StatTextYOffset);
        return BattleUiFactory.CreateText(
            root, name, "5",
            BattleUiTheme.StatsSize, color,
            BattleUiConstants.StatBoxSize, centered,
            TextAlignmentOptions.Center);
    }

    private static GameObject CreatePanel(
        Transform root,
        string name,
        Vector2 anchoredPos,
        string header,
        out TMP_Text text)
    {
        Image panel = BattleUiFactory.CreateImage(
            root, name, BattleUiTheme.LogPanel,
            PanelSize, anchoredPos);
        panel.raycastTarget = false;

        text = BattleUiFactory.CreateText(
            panel.transform, name + "Text", header,
            BattleUiTheme.LogSize, Color.white,
            new Vector2(PanelSize.x - 40f, PanelSize.y - 40f), Vector2.zero,
            TextAlignmentOptions.TopLeft);
        BattleUiFactory.Stretch(text.rectTransform, 18f);

        panel.gameObject.SetActive(false);
        return panel.gameObject;
    }
}
