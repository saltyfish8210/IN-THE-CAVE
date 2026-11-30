using System;
using System.Collections.Generic;
using InTheCave.Battle.Core;
using TMPro;
using UnityEngine;

/// <summary>
/// 玩家/敌人两排 3 张正面手牌，加上中心的一对 Reveal。
/// 玩家牌按“槽位”点击（槽位就是本局第几对），由 BattleView 负责交换 order。
/// </summary>
public sealed class HandView
{
    private readonly CardFaceView[] _playerCards;
    private readonly CardFaceView[] _enemyCards;
    private readonly CardFaceView _playerReveal;
    private readonly CardFaceView _enemyReveal;
    private readonly TMP_Text _playerStrengthText;
    private readonly TMP_Text _enemyStrengthText;
    private readonly Action<int> _onPlayerSlotClicked;

    private IReadOnlyList<CardKind> _playerHand;
    private IReadOnlyList<CardKind> _enemyHand;
    private IReadOnlyList<int> _playerOrder;
    private IReadOnlyList<int> _enemyOrder;
    private CardStrengthInput _playerStrength = new CardStrengthInput(0, 0, 5, 0);
    private CardStrengthInput _enemyStrength = new CardStrengthInput(0, 0, 5, 0);
    private bool _playerInteractable = true;

    public HandView(
        Transform root,
        int handSize,
        Action<int> onPlayerSlotClicked,
        CardCatalog cards,
        CardVisualCatalog visuals)
    {
        _onPlayerSlotClicked = onPlayerSlotClicked;

        _playerCards = new CardFaceView[handSize];
        for (int i = 0; i < handSize; i++)
        {
            int slot = i;
            float x = BattleUiConstants.PlayerHandCenter.x
                      + (i - (handSize - 1) * 0.5f) * BattleUiConstants.CardSpacing;
            CardFaceView card = new CardFaceView(
                root, "PlayerCard" + i, BattleUiConstants.CardSize,
                new Vector2(x, BattleUiConstants.PlayerHandCenter.y), cards, visuals);
            if (card.Button != null)
            {
                card.Button.onClick.AddListener(() => OnPlayerSlotClicked(slot));
            }
            card.SetVisible(false);
            _playerCards[i] = card;
        }

        _enemyCards = new CardFaceView[handSize];
        for (int i = 0; i < handSize; i++)
        {
            float x = BattleUiConstants.EnemyHandCenter.x
                      + (i - (handSize - 1) * 0.5f) * BattleUiConstants.CardSpacing;
            CardFaceView card = new CardFaceView(
                root, "EnemyCard" + i, BattleUiConstants.CardSize,
                new Vector2(x, BattleUiConstants.EnemyHandCenter.y), cards, visuals, interactive: false);
            card.SetVisible(false);
            _enemyCards[i] = card;
        }

        _playerReveal = new CardFaceView(
            root, "PlayerReveal", BattleUiConstants.RevealCardSize,
            BattleUiConstants.PlayerRevealSlot,
            cards, visuals, interactive: false);
        _enemyReveal = new CardFaceView(
            root, "EnemyReveal", BattleUiConstants.RevealCardSize,
            BattleUiConstants.EnemyRevealSlot,
            cards, visuals, interactive: false);
        _playerReveal.SetStrengthBadgeVisible(false);
        _enemyReveal.SetStrengthBadgeVisible(false);
        _playerReveal.SetVisible(false);
        _enemyReveal.SetVisible(false);

        _playerStrengthText = BattleUiFactory.CreateText(
            root, "PlayerStrength", string.Empty,
            BattleUiTheme.CenterStrengthSize, BattleUiTheme.BoardText,
            new Vector2(140f, 240f), new Vector2(180f, 0f),
            TextAlignmentOptions.Center);
        _enemyStrengthText = BattleUiFactory.CreateText(
            root, "EnemyStrength", string.Empty,
            BattleUiTheme.CenterStrengthSize, BattleUiTheme.BoardText,
            new Vector2(140f, 240f), new Vector2(-180f, 0f),
            TextAlignmentOptions.Center);
        _playerStrengthText.gameObject.SetActive(false);
        _enemyStrengthText.gameObject.SetActive(false);
    }

    public void SetHands(
        IReadOnlyList<CardKind> playerHand,
        IReadOnlyList<CardKind> enemyHand)
    {
        _playerHand = playerHand ?? new List<CardKind>();
        _enemyHand = enemyHand ?? new List<CardKind>();
        _playerOrder = IdentityOrder(_playerHand.Count);
        _enemyOrder = IdentityOrder(_enemyHand.Count);
        Render();
    }

    public void SetStats(
        BattleSide side,
        int hope,
        int faith,
        int maxFaith,
        int resolutePlays)
    {
        CardStrengthInput input = new CardStrengthInput(hope, faith, maxFaith, resolutePlays);
        if (side == BattleSide.Player) _playerStrength = input;
        else _enemyStrength = input;
        Render();
    }

    public void SetPlayerOrder(IReadOnlyList<int> order)
    {
        _playerOrder = order ?? IdentityOrder(_playerHand == null ? 0 : _playerHand.Count);
        Render();
    }

    public void SetEnemyOrder(IReadOnlyList<int> order)
    {
        _enemyOrder = order ?? IdentityOrder(_enemyHand == null ? 0 : _enemyHand.Count);
        Render();
    }

    public void SetPlayerCardsInteractable(bool interactable)
    {
        _playerInteractable = interactable;
        for (int i = 0; i < _playerCards.Length; i++)
        {
            _playerCards[i].SetInteractable(interactable);
        }
    }

    public void SetSelectedSlot(int slot)
    {
        for (int i = 0; i < _playerCards.Length; i++)
        {
            _playerCards[i].SetSelected(i == slot);
        }
    }

    public void ShowReveal(
        CardKind playerCard,
        CardKind enemyCard,
        int playerStrength,
        int enemyStrength)
    {
        _playerReveal.SetFaceUpResolved(playerCard, playerStrength);
        _playerReveal.SetVisible(true);
        _enemyReveal.SetFaceUpResolved(enemyCard, enemyStrength);
        _enemyReveal.SetVisible(true);

        _playerStrengthText.text = playerStrength.ToString();
        _playerStrengthText.gameObject.SetActive(true);
        _enemyStrengthText.text = enemyStrength.ToString();
        _enemyStrengthText.gameObject.SetActive(true);
    }

    public void HideReveal()
    {
        _playerReveal.SetVisible(false);
        _enemyReveal.SetVisible(false);
        _playerStrengthText.gameObject.SetActive(false);
        _enemyStrengthText.gameObject.SetActive(false);
    }

    private void OnPlayerSlotClicked(int slot)
    {
        if (!_playerInteractable) return;
        if (_onPlayerSlotClicked != null) _onPlayerSlotClicked(slot);
    }

    private void Render()
    {
        RenderSide(_playerCards, _playerHand, _playerOrder, true, _playerStrength);
        RenderSide(_enemyCards, _enemyHand, _enemyOrder, false, _enemyStrength);
    }

    private void RenderSide(
        CardFaceView[] views,
        IReadOnlyList<CardKind> hand,
        IReadOnlyList<int> order,
        bool playerSide,
        CardStrengthInput strength)
    {
        for (int slot = 0; slot < views.Length; slot++)
        {
            bool hasCard = hand != null && order != null
                           && slot < hand.Count && slot < order.Count;
            views[slot].SetVisible(hasCard);
            if (!hasCard) continue;

            views[slot].SetFaceUp(hand[order[slot]], strength);
            views[slot].SetInteractable(playerSide && _playerInteractable);
        }
    }

    private static IReadOnlyList<int> IdentityOrder(int count)
    {
        List<int> order = new List<int>(count);
        for (int i = 0; i < count; i++) order.Add(i);
        return order.AsReadOnly();
    }
}
