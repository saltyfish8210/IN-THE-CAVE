using System;
using System.Collections.Generic;
using InTheCave.Battle.Core;
using UnityEngine;

/// <summary>玩家手牌、敌人卡背和揭示卡；手牌数量由构造参数决定。</summary>
public sealed class HandView
{
    private const float PlayerHandY = -270f;
    private const float EnemyHandY = 290f;
    private const float RevealSpacing = 220f;

    private readonly CardFaceView[] _playerCards;
    private readonly CardFaceView[] _enemyCards;
    private readonly CardFaceView _playerReveal;
    private readonly CardFaceView _enemyReveal;

    public HandView(
        Transform root,
        int handSize,
        Action<int> onPlayerCardClicked,
        CardCatalog cards,
        CardVisualCatalog visuals)
    {
        _playerCards = new CardFaceView[handSize];
        for (int i = 0; i < handSize; i++)
        {
            int index = i;
            float x = (i - (handSize - 1) * 0.5f) * BattleUiConstants.CardSpacing;
            CardFaceView card = new CardFaceView(
                root, "PlayerCard" + i, BattleUiConstants.CardSize,
                new Vector2(x, PlayerHandY), cards, visuals);
            if (card.Button != null && onPlayerCardClicked != null)
            {
                card.Button.onClick.AddListener(() => onPlayerCardClicked(index));
            }
            card.SetVisible(false);
            _playerCards[i] = card;
        }

        _enemyCards = new CardFaceView[handSize];
        for (int i = 0; i < handSize; i++)
        {
            float x = (i - (handSize - 1) * 0.5f) * BattleUiConstants.CardSpacing;
            CardFaceView card = new CardFaceView(
                root, "EnemyCard" + i, BattleUiConstants.CardSize,
                new Vector2(x, EnemyHandY), cards, visuals, interactive: false);
            card.SetFaceDown();
            _enemyCards[i] = card;
        }

        _playerReveal = new CardFaceView(
            root, "PlayerReveal", BattleUiConstants.CardSize,
            new Vector2(-RevealSpacing * 0.5f, 10f), cards, visuals, interactive: false);
        _enemyReveal = new CardFaceView(
            root, "EnemyReveal", BattleUiConstants.CardSize,
            new Vector2(RevealSpacing * 0.5f, 10f), cards, visuals, interactive: false);
        _playerReveal.SetVisible(false);
        _enemyReveal.SetVisible(false);
    }

    public void SetPlayerHand(IReadOnlyList<CardKind> hand)
    {
        for (int i = 0; i < _playerCards.Length; i++)
        {
            bool visible = i < hand.Count;
            _playerCards[i].SetVisible(visible);
            if (visible)
            {
                _playerCards[i].SetFaceUp(hand[i]);
                _playerCards[i].SetInteractable(true);
                _playerCards[i].SetSelected(false);
            }
        }
    }

    public void SetEnemyHandCount(int count)
    {
        for (int i = 0; i < _enemyCards.Length; i++)
        {
            bool visible = i < count;
            _enemyCards[i].SetVisible(visible);
            if (visible)
            {
                _enemyCards[i].SetFaceDown();
            }
        }
    }

    public void SetPlayerCardsInteractable(bool interactable)
    {
        for (int i = 0; i < _playerCards.Length; i++)
        {
            _playerCards[i].SetInteractable(interactable);
        }
    }

    public void Select(int index)
    {
        for (int i = 0; i < _playerCards.Length; i++)
        {
            _playerCards[i].SetSelected(i == index);
        }
    }

    public void ClearSelection()
    {
        for (int i = 0; i < _playerCards.Length; i++)
        {
            _playerCards[i].SetSelected(false);
        }
    }

    public void ShowReveal(CardKind playerCard, CardKind enemyCard)
    {
        _playerReveal.SetFaceUp(playerCard);
        _playerReveal.SetVisible(true);
        _enemyReveal.SetFaceUp(enemyCard);
        _enemyReveal.SetVisible(true);
    }

    public void HideReveal()
    {
        _playerReveal.SetVisible(false);
        _enemyReveal.SetVisible(false);
    }
}
