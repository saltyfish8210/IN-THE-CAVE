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
    private readonly string _enemyName;

    public BattleOverlayView(Transform root, string enemyName, Action returnToMap)
    {
        _enemyName = string.IsNullOrEmpty(enemyName) ? "Enemy" : enemyName;
        Image deckDim = BattleUiFactory.CreateImage(
            root, "DeckOverlay", BattleUiTheme.OverlayDim,
            BattleUiConstants.ReferenceResolution, Vector2.zero);
        deckDim.raycastTarget = true;
        _deckOverlay = deckDim.gameObject;

        BattleUiFactory.CreateText(
            deckDim.transform, "DeckTitle", "DECK INSPECTION",
            BattleUiTheme.OverlayTitleSize, Color.white,
            new Vector2(900f, 60f), new Vector2(0f, 320f),
            TextAlignmentOptions.Center);

        _deckText = BattleUiFactory.CreateText(
            deckDim.transform, "DeckBody", string.Empty,
            BattleUiTheme.OverlayBodySize, Color.white,
            new Vector2(1100f, 540f), new Vector2(0f, 10f),
            TextAlignmentOptions.TopLeft);

        Button close = BattleUiFactory.CreateButton(
            deckDim.transform, "DeckClose", "CLOSE",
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
            gameOverDim.transform, "ReturnButton", "RETURN TO MAP",
            new Vector2(300f, 62f), new Vector2(0f, -120f), out _);
        returnButton.onClick.AddListener(() =>
        {
            if (returnToMap != null) returnToMap();
        });

        _gameOverOverlay.SetActive(false);
    }

    public void ShowDeckInspection(DeckInspectionInfo info)
    {
        _deckText.text = DeckInspectionFormatter.Format(info);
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
        switch (outcome)
        {
            case BattleOutcome.PlayerWin:
                _gameOverTitle.text = "YOU WIN";
                break;
            case BattleOutcome.EnemyWin:
                _gameOverTitle.text = "YOU LOSE";
                break;
            case BattleOutcome.Draw:
                _gameOverTitle.text = "DRAW — COUNTED AS DEFEAT";
                break;
            default:
                _gameOverTitle.text = "BATTLE OVER";
                break;
        }

        _gameOverDetail.text =
            "Your HOPE " + playerHope + "/" + maxHope
            + " · FAITH " + playerFaith + "/" + maxFaith
            + "     /     " + _enemyName + " HOPE " + enemyHope + "/" + maxHope
            + " · FAITH " + enemyFaith + "/" + maxFaith;
        _gameOverOverlay.SetActive(true);
    }
}
