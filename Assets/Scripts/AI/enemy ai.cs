using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemyai : MonoBehaviour
{
    private int turn = 0;

    public void AIDrawCard(string name)
    {
        UniversalController enemy = GameManager.Instance != null ? GameManager.Instance.enemy : null;
        if (enemy == null)
        {
            return;
        }

        Debug.Log($"[SimpleAI] 第 {turn + 1} 回合抽卡开始...");
        enemy.DrawCard();
    }

    public void AIPlayCard(string name)
    {
        turn++;

        UniversalController enemy = GameManager.Instance != null ? GameManager.Instance.enemy : null;
        if (enemy == null || enemy.handZone == null || enemy.battlefield == null)
        {
            return;
        }

        Debug.Log($"[SimpleAI] 第 {turn} 回合开始出牌");

        List<CardEntity> playableCards = enemy.handZone.GetAllCards();
        if (playableCards.Count == 0)
        {
            Debug.Log("[SimpleAI] 手牌为空，跳过出牌");
            return;
        }

        CardEntity chosenCard = playableCards.Find(card =>
            card != null &&
            card.CardData != null &&
            card.IsOnHand &&
            card.Owner == enemy &&
            card.CardData.FaithCost <= enemy.resourceSystem.CurrentFaith);

        if (chosenCard == null)
        {
            Debug.Log("[SimpleAI] 没有能支付费用的卡牌，跳过出牌");
            return;
        }

        bool preferFrontRow = ShouldPreferFrontRow(chosenCard);
        bool placed = enemy.battlefield.AutoPlaceCard(chosenCard, enemy.handZone, preferFrontRow);

        if (!placed)
        {
            placed = enemy.battlefield.AutoPlaceCard(chosenCard, enemy.handZone, !preferFrontRow);
        }

        if (placed)
        {
            Debug.Log($"[SimpleAI] 已放置卡牌: {chosenCard.CardData.CardName}");
        }
        else
        {
            Debug.LogWarning($"[SimpleAI] 没有可用位置放置卡牌: {chosenCard.CardData.CardName}");
        }
    }

    private bool ShouldPreferFrontRow(CardEntity card)
    {
        if (card == null || card.CardData == null)
        {
            return true;
        }

        if (card.CardData.CanPlaceFront && !card.CardData.CanPlaceBack)
        {
            return true;
        }

        if (!card.CardData.CanPlaceFront && card.CardData.CanPlaceBack)
        {
            return false;
        }

        if (card.CardData.HasEffect(SpecialEffect.Healer))
        {
            return false;
        }

        return true;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
