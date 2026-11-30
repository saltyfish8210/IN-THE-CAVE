using System;
using InTheCave.Battle.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>牌库查看和战斗结束两个弹层，统一构建与显隐。</summary>
public sealed class BattleOverlayView
{
    private readonly GameObject _deckOverlay;
    private readonly TMP_Text _deckText;
    private readonly GameObject _gameOverOverlay;
    private readonly TMP_Text _gameOverTitle;
    private readonly TMP_Text _gameOverDetail;
    private readonly GameObject _tutorialOverlay;
    private readonly string _enemyName;
    private Action _onTutorialDismiss;

    public BattleOverlayView(Transform root, string enemyName, Action returnToMap)
    {
        _enemyName = string.IsNullOrEmpty(enemyName) ? "敌人" : enemyName;
        Image deckDim = BattleUiFactory.CreateImage(
            root, "DeckOverlay", BattleUiTheme.OverlayDim,
            BattleUiConstants.ReferenceResolution, Vector2.zero);
        deckDim.raycastTarget = true;
        _deckOverlay = deckDim.gameObject;

        BattleUiFactory.CreateText(
            deckDim.transform, "DeckTitle", "牌组信息",
            BattleUiTheme.OverlayTitleSize, Color.white,
            new Vector2(900f, 60f), new Vector2(0f, 320f),
            TextAlignmentOptions.Center);

        _deckText = BattleUiFactory.CreateText(
            deckDim.transform, "DeckBody", string.Empty,
            BattleUiTheme.DeckBodySize, Color.white,
            new Vector2(1100f, 540f), new Vector2(0f, 10f),
            TextAlignmentOptions.TopLeft);

        Button close = BattleUiFactory.CreateButton(
            deckDim.transform, "DeckClose", "关闭",
            new Vector2(220f, 56f), new Vector2(0f, -330f), out _);
        close.onClick.AddListener(() => _deckOverlay.SetActive(false));

        _deckOverlay.SetActive(false);

        Image gameOverDim = BattleUiFactory.CreateImage(
            root, "GameOverOverlay", BattleUiTheme.GameOverDim,
            BattleUiConstants.ReferenceResolution, Vector2.zero);
        gameOverDim.raycastTarget = true;
        _gameOverOverlay = gameOverDim.gameObject;

        _gameOverTitle = BattleUiFactory.CreateText(
            gameOverDim.transform, "GameOverTitle", string.Empty,
            BattleUiTheme.GameOverTitleSize, BattleUiTheme.Title,
            new Vector2(1200f, 100f), new Vector2(0f, 120f),
            TextAlignmentOptions.Center);

        _gameOverDetail = BattleUiFactory.CreateText(
            gameOverDim.transform, "GameOverDetail", string.Empty,
            BattleUiTheme.GameOverDetailSize, Color.white,
            new Vector2(900f, 60f), new Vector2(0f, 20f),
            TextAlignmentOptions.Center);

        Button returnButton = BattleUiFactory.CreateButton(
            gameOverDim.transform, "ReturnButton", "返回地图",
            new Vector2(300f, 62f), new Vector2(0f, -120f), out _);
        returnButton.onClick.AddListener(() =>
        {
            if (returnToMap != null) returnToMap();
        });

        _gameOverOverlay.SetActive(false);

        Image tutorialDim = BattleUiFactory.CreateImage(
            root, "TutorialOverlay", BattleUiTheme.OverlayDim,
            BattleUiConstants.ReferenceResolution, Vector2.zero);
        tutorialDim.raycastTarget = true;
        _tutorialOverlay = tutorialDim.gameObject;

        BattleUiFactory.CreateText(
            tutorialDim.transform, "TutorialTitle", BattleLocalization.TutorialTitle,
            BattleUiTheme.OverlayTitleSize, BattleUiTheme.Title,
            new Vector2(1100f, 70f), new Vector2(0f, 400f),
            TextAlignmentOptions.Center);

        BattleUiFactory.CreateText(
            tutorialDim.transform, "TutorialBody", BattleLocalization.TutorialBody,
            BattleUiTheme.TutorialBodySize, Color.white,
            new Vector2(1000f, 520f), new Vector2(0f, 10f),
            TextAlignmentOptions.TopLeft);

        Button startButton = BattleUiFactory.CreateButton(
            tutorialDim.transform, "TutorialStart", "开始战斗",
            new Vector2(340f, 64f), new Vector2(0f, -390f), out _);
        startButton.onClick.AddListener(DismissTutorial);

        _tutorialOverlay.SetActive(false);
    }

    public void ShowTutorial(Action onDismiss)
    {
        _onTutorialDismiss = onDismiss;
        _tutorialOverlay.SetActive(true);
    }

    private void DismissTutorial()
    {
        _tutorialOverlay.SetActive(false);
        Action callback = _onTutorialDismiss;
        _onTutorialDismiss = null;
        if (callback != null) callback();
    }

    public void ShowDeckInspection(DeckInspectionInfo info)
    {
        _deckText.text = BattleLocalization.FormatDeck(info);
        _deckOverlay.SetActive(true);
    }

    public void ShowGameOver(
        BattleOutcome outcome,
        int playerHope,
        int playerFaith,
        int enemyHope,
        int enemyFaith,
        int maxHope,
        int maxFaith)
    {
        _gameOverTitle.text = BattleLocalization.OutcomeText(outcome);

        string hopeHex = ColorUtility.ToHtmlStringRGB(BattleUiTheme.HopeValue);
        string faithHex = ColorUtility.ToHtmlStringRGB(BattleUiTheme.FaithValue);
        _gameOverDetail.text =
            "你的希望 <color=#" + hopeHex + ">" + playerHope + "</color>"
            + " · 信仰 <color=#" + faithHex + ">" + playerFaith + "</color>"
            + "     /     " + _enemyName
            + " 希望 <color=#" + hopeHex + ">" + enemyHope + "</color>"
            + " · 信仰 <color=#" + faithHex + ">" + enemyFaith + "</color>";
        _gameOverOverlay.SetActive(true);
    }
}
