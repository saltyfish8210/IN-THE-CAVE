using System;
using System.Collections.Generic;
using InTheCave.Battle.Core;
using UnityEngine;

/// <summary>
/// v1 可玩界面门面：布局/手牌/弹层分别由 BattleLayout、HandView、BattleOverlayView 负责。
/// 正式美术可以替换这些子视图，IBattleView 与流程层不变。
/// </summary>
public sealed class BattleView : IBattleView
{
    private enum Mode
    {
        None,
        Choose,
        Continue,
        GameOver
    }

    private readonly List<string> _logLines = new List<string>();

    private Mode _mode = Mode.None;
    private int _selectedIndex = -1;
    private BattleLayoutWidgets _widgets;
    private HandView _hand;
    private BattleOverlayView _overlay;
    private string _enemyName = "Enemy";

    public event Action<int> PlayRequested;
    public event Action ContinueRequested;
    public event Action InspectRequested;
    public event Action ReturnToMapRequested;

    public static BattleView Create(Transform parent, BattleViewContext context)
    {
        BattleView view = new BattleView();
        view.Build(parent, context);
        return view;
    }

    public void SetStats(BattleSide side, int hope, int faith, int maxHope, int maxFaith)
    {
        TMPro.TMP_Text target = side == BattleSide.Player
            ? _widgets.PlayerStats
            : _widgets.EnemyStats;
        target.text = "HOPE " + hope + "/" + maxHope
                      + "     FAITH " + faith + "/" + maxFaith;
    }

    public void SetRoundTurn(int round, int turn, int turnsPerRound)
    {
        _widgets.Round.text = "ROUND " + round + "  ·  TURN " + turn + " / " + turnsPerRound;
    }

    public void SetEnemyHandCount(int count)
    {
        _hand.SetEnemyHandCount(count);
    }

    public void ShowChoosePhase(IReadOnlyList<CardKind> hand)
    {
        _mode = Mode.Choose;
        _selectedIndex = -1;
        _hand.SetPlayerHand(hand);
        _hand.HideReveal();
        _hand.ClearSelection();

        _widgets.ActionLabel.text = "PLAY SELECTED";
        _widgets.ActionButton.interactable = true;

        ShowMessage("Choose one card to play this turn.");
    }

    public void ShowReveal(CardKind playerCard, CardKind enemyCard)
    {
        _hand.ShowReveal(playerCard, enemyCard);
    }

    public void ShowTurnResult(TurnResult result)
    {
        _mode = Mode.Continue;
        _widgets.ActionLabel.text = "CONTINUE";
        _widgets.ActionButton.interactable = true;
        _hand.SetPlayerCardsInteractable(false);
        _hand.ClearSelection();

        ShowMessage("Turn resolved.");
    }

    public void ShowRoundEnd(int round)
    {
        _mode = Mode.Continue;
        _widgets.ActionLabel.text = "CONTINUE";
        _widgets.ActionButton.interactable = true;

        ShowMessage("Round " + round + " complete — both sides survive. Reshuffling.");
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
        _mode = Mode.GameOver;
        _widgets.ActionButton.interactable = false;
        _overlay.ShowGameOver(
            outcome,
            playerHope,
            playerFaith,
            enemyHope,
            enemyFaith,
            maxHope,
            maxFaith);
    }

    public void ShowDeckInspection(DeckInspectionInfo info)
    {
        _overlay.ShowDeckInspection(info);
    }

    public void AppendLog(string line)
    {
        if (string.IsNullOrEmpty(line)) return;

        _logLines.Add(line);
        while (_logLines.Count > BattleUiConstants.MaxLogLines)
        {
            _logLines.RemoveAt(0);
        }
        _widgets.LogText.text = string.Join("\n", _logLines);
    }

    public void ShowMessage(string message)
    {
        _widgets.Message.text = message ?? string.Empty;
    }

    public void ShowEnemyThinking()
    {
        ShowMessage(_enemyName + " is thinking...");
    }

    private void Build(Transform parent, BattleViewContext context)
    {
        BattleUiFactory.EnsureEventSystem();
        Canvas canvas = BattleUiFactory.CreateCanvas(parent, "BattleCanvas");
        Transform root = canvas.transform;

        _enemyName = string.IsNullOrEmpty(context.EnemyName) ? "Enemy" : context.EnemyName;
        _widgets = BattleLayout.Build(root, _enemyName, context.IsFinal);
        _widgets.InteractionsText.text = "CARD INTERACTIONS\n\n"
            + BattleInteractionFormatter.FormatText(context.PlayerDeck, context.EnemyDeck);
        _hand = new HandView(
            root, context.HandSize, OnPlayerCardClicked, context.Cards, context.Visuals);
        _overlay = new BattleOverlayView(root, _enemyName, () =>
        {
            if (ReturnToMapRequested != null) ReturnToMapRequested();
        });

        _widgets.ActionButton.onClick.AddListener(OnActionClicked);
        _widgets.InspectButton.onClick.AddListener(() =>
        {
            if (InspectRequested != null) InspectRequested();
        });
    }

    private void OnPlayerCardClicked(int index)
    {
        if (_mode != Mode.Choose) return;

        _selectedIndex = index;
        _hand.Select(index);
    }

    private void OnActionClicked()
    {
        if (_selectedIndex < 0 && _mode == Mode.Choose)
        {
            ShowMessage("Select a card first.");
            return;
        }

        switch (_mode)
        {
            case Mode.Choose:
                if (PlayRequested != null) PlayRequested(_selectedIndex);
                break;
            case Mode.Continue:
                if (ContinueRequested != null) ContinueRequested();
                break;
        }
    }
}
