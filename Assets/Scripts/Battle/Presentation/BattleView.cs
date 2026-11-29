using System;
using System.Collections.Generic;
using InTheCave.Battle.Core;
using UnityEngine;

/// <summary>
/// 战斗界面门面：双方手牌公开、点击交换顺序、LOCK ORDER、逐对揭示了。
/// 布局/手牌/弹层仍由 BattleLayout、HandView、BattleOverlayView 负责。
/// </summary>
public sealed class BattleView : IBattleView
{
    private enum Mode
    {
        None,
        Ordering,
        Waiting,
        Resolving,
        RoundEnd,
        GameOver
    }

    private readonly List<string> _logLines = new List<string>();

    private Mode _mode = Mode.None;
    private CardOrderDraft _draft;
    private int _selectedSlot = -1;
    private IReadOnlyList<CardKind> _playerHand;
    private IReadOnlyList<CardKind> _enemyHand;

    private BattleLayoutWidgets _widgets;
    private HandView _hand;
    private BattleOverlayView _overlay;
    private string _enemyName = "Enemy";
    private CardCatalog _cards = CardCatalog.Default;

    public event Action<IReadOnlyList<int>> OrderLockRequested;
    public event Action ContinueRequested;
    public event Action InspectRequested;
    public event Action ReturnToMapRequested;

    public static BattleView Create(Transform parent, BattleViewContext context)
    {
        BattleView view = new BattleView();
        view.Build(parent, context);
        return view;
    }

    public void SetStats(
        BattleSide side,
        int hope,
        int faith,
        int maxHope,
        int maxFaith,
        int resolutePlays)
    {
        TMPro.TMP_Text target = side == BattleSide.Player
            ? _widgets.PlayerStats
            : _widgets.EnemyStats;
        target.text = "HOPE " + hope + "/" + maxHope
                      + "     FAITH " + faith + "/" + maxFaith;
        if (_hand != null)
        {
            _hand.SetStats(side, hope, faith, maxFaith, resolutePlays);
        }
    }

    public void SetRoundPair(int round, int pair, int pairs)
    {
        int shown = Math.Max(1, Math.Min(pair, pairs));
        _widgets.Round.text = "ROUND " + round + "  ·  PAIR " + shown + "/" + pairs;
    }

    public void ShowOrderChoose(
        IReadOnlyList<CardKind> playerHand,
        IReadOnlyList<CardKind> enemyHand,
        bool enemyLocked)
    {
        _mode = Mode.Ordering;
        _playerHand = playerHand ?? new List<CardKind>();
        _enemyHand = enemyHand ?? new List<CardKind>();
        _draft = new CardOrderDraft(_playerHand);
        _selectedSlot = -1;

        _hand.SetHands(_playerHand, _enemyHand);
        _hand.SetSelectedSlot(-1);
        _hand.SetPlayerCardsInteractable(true);
        _hand.HideReveal();

        _widgets.ReferenceText.text = "CARD STRENGTH & EFFECTS\n\n"
            + CardReferenceFormatter.Format(_playerHand, _enemyHand, _cards);
        _widgets.ActionLabel.text = "LOCK ORDER";
        _widgets.ActionButton.interactable = true;
        _widgets.Message.text = "Both hands are revealed. Click two cards to swap, then LOCK ORDER."
            + (enemyLocked ? "  Enemy has locked an order." : string.Empty);
    }

    public void ShowPlayerOrderLocked(IReadOnlyList<int> order)
    {
        _mode = Mode.Waiting;
        _hand.SetPlayerOrder(order);
        _hand.SetPlayerCardsInteractable(false);
        _hand.SetSelectedSlot(-1);
        _widgets.ActionLabel.text = "LOCKED";
        _widgets.ActionButton.interactable = false;
        _widgets.Message.text = "Your order is locked. Waiting for opponent...";
    }

    public void ShowWaitingForOpponent()
    {
        _mode = Mode.Waiting;
        _widgets.ActionButton.interactable = false;
        _widgets.ActionLabel.text = "WAITING";
        _widgets.Message.text = "Waiting for opponent's order...";
    }

    public void ShowOrdersRevealed(
        IReadOnlyList<int> playerOrder,
        IReadOnlyList<int> enemyOrder,
        IReadOnlyList<CardKind> playerHand,
        IReadOnlyList<CardKind> enemyHand)
    {
        _mode = Mode.Resolving;
        _playerHand = playerHand ?? _playerHand;
        _enemyHand = enemyHand ?? _enemyHand;

        _hand.SetHands(_playerHand, _enemyHand);
        _hand.SetPlayerOrder(playerOrder);
        _hand.SetEnemyOrder(enemyOrder);
        _hand.SetPlayerCardsInteractable(false);
        _hand.SetSelectedSlot(-1);
        _hand.HideReveal();

        _widgets.ActionLabel.text = "RESOLVING...";
        _widgets.ActionButton.interactable = false;
        _widgets.Message.text = "Both orders are locked — resolving pairs...";
    }

    public void ShowPairResolution(PairResolution resolution, bool waitForClick)
    {
        _mode = Mode.Resolving;
        _hand.ShowReveal(
            resolution.PlayerCard,
            resolution.EnemyCard,
            resolution.PlayerStrength,
            resolution.EnemyStrength);
        string message = FormatPairMessage(resolution);
        if (waitForClick)
        {
            message += "\nClick left mouse to continue.";
        }
        _widgets.Message.text = message;
    }

    public void ShowRoundEnd(int round)
    {
        _mode = Mode.RoundEnd;
        _widgets.ActionLabel.text = "CONTINUE";
        _widgets.ActionButton.interactable = true;
        _widgets.Message.text = "Round " + round + " complete. Next round reshuffles both decks.";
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
        _widgets.ActionLabel.text = "BATTLE OVER";
        _hand.SetPlayerCardsInteractable(false);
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
        _widgets.Message.text = _enemyName + " is choosing an order...";
    }

    private void OnPlayerCardClicked(int slot)
    {
        if (_mode != Mode.Ordering || _draft == null)
        {
            return;
        }

        if (_selectedSlot < 0)
        {
            _selectedSlot = slot;
            _hand.SetSelectedSlot(slot);
            return;
        }

        if (_selectedSlot == slot)
        {
            _selectedSlot = -1;
            _hand.SetSelectedSlot(-1);
            return;
        }

        _draft.Swap(_selectedSlot, slot);
        _selectedSlot = -1;
        _hand.SetPlayerOrder(_draft.Order);
        _hand.SetSelectedSlot(-1);
    }

    private void OnActionClicked()
    {
        if (_mode == Mode.Ordering)
        {
            if (_draft == null || !_draft.IsValid())
            {
                ShowMessage("Invalid order.");
                return;
            }

            _mode = Mode.Waiting;
            _hand.SetPlayerCardsInteractable(false);
            _hand.SetSelectedSlot(-1);
            _widgets.ActionLabel.text = "LOCKED";
            _widgets.ActionButton.interactable = false;
            _widgets.Message.text = "Your order is locked. Waiting for opponent...";

            if (OrderLockRequested != null)
            {
                OrderLockRequested(_draft.ToArray());
            }
            return;
        }

        if (_mode == Mode.RoundEnd)
        {
            if (ContinueRequested != null) ContinueRequested();
        }
    }

    private string FormatPairMessage(PairResolution resolution)
    {
        string playerName = BattleText.KindName(resolution.PlayerCard, _cards);
        string enemyName = BattleText.KindName(resolution.EnemyCard, _cards);

        string outcome;
        switch (resolution.Outcome)
        {
            case PairOutcome.PlayerWin:
                outcome = "You win — " + _enemyName + " loses "
                          + resolution.EnemyFaithLoss + " FAITH";
                break;
            case PairOutcome.EnemyWin:
                outcome = _enemyName + " wins — you lose "
                          + resolution.PlayerFaithLoss + " FAITH";
                break;
            default:
                outcome = "Tie — you lose " + resolution.PlayerFaithLoss
                          + ", " + _enemyName + " loses " + resolution.EnemyFaithLoss + " FAITH";
                break;
        }

        return "PAIR " + resolution.PairNumber
               + " — You " + playerName + " (STR " + resolution.PlayerStrength + ")"
               + " vs " + _enemyName + " " + enemyName + " (STR " + resolution.EnemyStrength + ")"
               + (resolution.ForcedWinnerApplied ? " [effect override]" : string.Empty)
               + (resolution.ResultSwapped ? " [CAVE swap]" : string.Empty)
               + ": " + outcome + ".";
    }

    private void Build(Transform parent, BattleViewContext context)
    {
        BattleUiFactory.EnsureEventSystem();
        Canvas canvas = BattleUiFactory.CreateCanvas(parent, "BattleCanvas");
        Transform root = canvas.transform;

        _enemyName = string.IsNullOrEmpty(context.EnemyName) ? "Enemy" : context.EnemyName;
        _cards = context.Cards ?? CardCatalog.Default;

        _widgets = BattleLayout.Build(root, _enemyName, context.IsFinal);
        _widgets.ReferenceText.text = "CARD STRENGTH & EFFECTS\n\n"
            + "Both hands will be revealed at the start of each round.";
        _widgets.ActionButton.onClick.AddListener(OnActionClicked);
        _widgets.InspectButton.onClick.AddListener(() =>
        {
            if (InspectRequested != null) InspectRequested();
        });

        _hand = new HandView(
            root, context.HandSize, OnPlayerCardClicked, context.Cards, context.Visuals);
        _overlay = new BattleOverlayView(root, _enemyName, () =>
        {
            if (ReturnToMapRequested != null) ReturnToMapRequested();
        });
    }
}
