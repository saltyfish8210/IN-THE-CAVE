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
    private BattleConfig _config = BattleConfig.Default;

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
        if (side == BattleSide.Player)
        {
            _widgets.PlayerHope.text = hope.ToString();
            _widgets.PlayerFaith.text = faith.ToString();
        }
        else
        {
            _widgets.EnemyHope.text = hope.ToString();
            _widgets.EnemyFaith.text = faith.ToString();
        }

        if (_hand != null)
        {
            _hand.SetStats(side, hope, faith, maxFaith, resolutePlays);
        }
    }

    public void SetRoundPair(int round, int pair, int pairs)
    {
        int shown = Math.Max(1, Math.Min(pair, pairs));
        _widgets.Round.text = BattleLocalization.RoundText(round, shown, pairs);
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

        _widgets.ReferenceText.text = BattleLocalization.ReferenceText(
            _playerHand, _enemyHand, _cards);
        _widgets.ActionLabel.text = "锁定\n顺序";
        _widgets.ActionButton.interactable = true;
        _widgets.EnemyStatus.text = enemyLocked ? "已锁定" : "思考中";
        _widgets.Message.text = "双方手牌已公开。点两张牌交换顺序，然后按“锁定顺序”。"
            + (enemyLocked ? "  敌人已锁定顺序。" : string.Empty);
    }

    public void ShowPlayerOrderLocked(IReadOnlyList<int> order)
    {
        _mode = Mode.Waiting;
        _hand.SetPlayerOrder(order);
        _hand.SetPlayerCardsInteractable(false);
        _hand.SetSelectedSlot(-1);
        _widgets.ActionLabel.text = "已锁定";
        _widgets.ActionButton.interactable = false;
        _widgets.EnemyStatus.text = "思考中";
        _widgets.Message.text = "你已锁定顺序，等待对手……";
    }

    public void ShowWaitingForOpponent()
    {
        _mode = Mode.Waiting;
        _widgets.ActionButton.interactable = false;
        _widgets.ActionLabel.text = "等待";
        _widgets.EnemyStatus.text = "思考中";
        _widgets.Message.text = "等待对手锁定顺序……";
    }

    public void ShowEnemyOrderLocked()
    {
        _widgets.EnemyStatus.text = "已锁定";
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

        _widgets.ActionLabel.text = "结算中";
        _widgets.ActionButton.interactable = false;
        _widgets.EnemyStatus.text = "已锁定";
        _widgets.Message.text = "双方顺序已锁定，开始结算……";
        AppendLog("双方顺序已锁定。");
    }

    public void ShowPairResolution(
        PairResolution resolution,
        int roundNumber,
        bool waitForClick)
    {
        _mode = Mode.Resolving;
        _hand.ShowReveal(
            resolution.PlayerCard,
            resolution.EnemyCard,
            resolution.PlayerStrength,
            resolution.EnemyStrength);

        string pairText = BattleLocalization.FormatPair(
            resolution, _cards, _enemyName, roundNumber);
        _widgets.Message.text = waitForClick
            ? pairText + "\n点击鼠标继续。"
            : pairText;
        AppendLog(pairText);
    }

    public void ShowRoundEnd(int round)
    {
        _mode = Mode.RoundEnd;
        _widgets.ActionLabel.text = "继续";
        _widgets.ActionButton.interactable = true;
        _widgets.EnemyStatus.text = "下一局";
        _widgets.Message.text = "第 " + round + " 局结束。下一局双方重新洗牌发牌。";
        AppendLog("第 " + round + " 局结束。");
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
        _widgets.ActionLabel.text = "战斗结束";
        _widgets.EnemyStatus.text = string.Empty;
        _hand.SetPlayerCardsInteractable(false);
        AppendLog("战斗结束：" + BattleLocalization.OutcomeText(outcome) + "。");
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

    public void ShowTutorial(Action onDismiss)
    {
        _overlay.ShowTutorial(onDismiss);
    }

    public void ToggleReference()
    {
        _widgets.ReferencePanel.SetActive(!_widgets.ReferencePanel.activeSelf);
    }

    public void ToggleLog()
    {
        _widgets.LogPanel.SetActive(!_widgets.LogPanel.activeSelf);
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

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        Debug.Log("[Battle] " + line);
#endif
    }

    public void ShowMessage(string message)
    {
        _widgets.Message.text = message ?? string.Empty;
    }

    public void ShowEnemyThinking()
    {
        _widgets.EnemyStatus.text = "思考中";
        _widgets.Message.text = _enemyName + " 正在选择顺序……";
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
                ShowMessage("顺序无效。");
                return;
            }

            _mode = Mode.Waiting;
            _hand.SetPlayerCardsInteractable(false);
            _hand.SetSelectedSlot(-1);
            _widgets.ActionLabel.text = "已锁定";
            _widgets.ActionButton.interactable = false;
            _widgets.Message.text = "你已锁定顺序，等待对手……";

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

    private void Build(Transform parent, BattleViewContext context)
    {
        BattleUiFactory.EnsureEventSystem();
        Canvas canvas = BattleUiFactory.CreateCanvas(parent, "BattleCanvas");
        Transform root = canvas.transform;

        _enemyName = BattleLocalization.EnemyName(context.EnemyName);
        _cards = context.Cards ?? CardCatalog.Default;
        _config = context.Config ?? BattleConfig.Default;

        _widgets = BattleLayout.Build(root, _enemyName);
        _widgets.ReferenceText.text = "卡牌强度与效果\n\n每局开始时双方手牌公开。";
        _widgets.ActionButton.onClick.AddListener(OnActionClicked);
        _widgets.InspectButton.onClick.AddListener(() =>
        {
            if (InspectRequested != null) InspectRequested();
        });

        _hand = new HandView(
            root, context.HandSize, OnPlayerCardClicked, context.Cards, context.Visuals);

        // Panels sit above the card/reveal layer but below the modal overlays,
        // so opening them never gets hidden by a revealed card.
        _widgets.ReferencePanel.transform.SetAsLastSibling();
        _widgets.LogPanel.transform.SetAsLastSibling();

        _overlay = new BattleOverlayView(root, _enemyName, () =>
        {
            if (ReturnToMapRequested != null) ReturnToMapRequested();
        });
    }
}
