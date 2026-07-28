using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class CardActionExecutor
{
    public static IEnumerator Execute(GameManager gameManager, CardEntity card)
    {
        if (gameManager == null || card == null || !card.HasActionAbility)
        {
            yield break;
        }

        if (card.CardData.HasEffect(SpecialEffect.Attack))
        {
            yield return PerformAttackAction(gameManager, card);
        }
        else if (card.CardData.HasEffect(SpecialEffect.Healer))
        {
            yield return PerformHealAction(gameManager, card);
        }
        else if (card.CardData.HasEffect(SpecialEffect.Guardian))
        {
            yield return PerformGuardAction(gameManager, card);
        }
    }

    private static IEnumerator PerformAttackAction(GameManager gameManager, CardEntity attacker)
    {
        List<CardEntity> targets = GetAttackTargets(gameManager, attacker);
        if (targets == null || targets.Count == 0)
        {
            yield break;
        }

        foreach (var target in targets)
        {
            if (target == null || !target.CardData.IsAlive)
                continue;

            Debug.Log($"{attacker.CardData.CardName} 攻击 {target.CardData.CardName}");
            int damage = CalculateDamage(attacker, target);
            target.TakeDamage(damage);
            yield return new WaitForSeconds(0.25f);
        }
    }

    private static IEnumerator PerformHealAction(GameManager gameManager, CardEntity healer)
    {
        List<CardEntity> targets = GetSupportTargets(gameManager, healer);
        if (targets == null || targets.Count == 0)
        {
            yield break;
        }

        foreach (var target in targets)
        {
            if (target == null || target == healer || !target.CardData.IsAlive)
                continue;

            Debug.Log($"{healer.CardData.CardName} 治疗 {target.CardData.CardName}");
            target.Heal(healer.CardData.Power);
            yield return new WaitForSeconds(0.25f);
            break;
        }
    }

    private static IEnumerator PerformGuardAction(GameManager gameManager, CardEntity guardian)
    {
        if (guardian.guardedCard != null)
        {
            guardian.guardedCard.guardian = null;
            guardian.guardedCard.isguarded = false;
        }

        List<CardEntity> targets = GetSupportTargets(gameManager, guardian);
        if (targets == null || targets.Count == 0)
        {
            yield break;
        }

        foreach (var target in targets)
        {
            if (target == null || target == guardian || !target.CardData.IsAlive)
                continue;

            Debug.Log($"{guardian.CardData.CardName} 保护 {target.CardData.CardName}");
            guardian.guardedCard = target;
            target.isguarded = true;
            target.guardian = guardian;
            yield return new WaitForSeconds(0.25f);
            break;
        }
    }

    private static List<CardEntity> GetAttackTargets(GameManager gameManager, CardEntity attacker)
    {
        bool isAttackerPlayer = attacker.Owner == gameManager.player;
        CardZone opponentBattlefield = isAttackerPlayer ? gameManager.enemyBattlefield : gameManager.playerBattlefield;

        if (opponentBattlefield == null)
            return new List<CardEntity>();

        List<CardEntity> candidates = new List<CardEntity>(opponentBattlefield.GetAllCards());
        candidates.RemoveAll(card => card == null || !card.CardData.IsAlive);

        return TargetSelector.SelectTargets(attacker, candidates, attacker.CardData.TargetRule);
    }

    private static List<CardEntity> GetSupportTargets(GameManager gameManager, CardEntity source)
    {
        bool isSourcePlayer = source.Owner == gameManager.player;
        CardZone allyBattlefield = isSourcePlayer ? gameManager.playerBattlefield : gameManager.enemyBattlefield;

        if (allyBattlefield == null)
            return new List<CardEntity>();

        List<CardEntity> candidates = new List<CardEntity>(allyBattlefield.GetAllCards());
        candidates.RemoveAll(card => card == null || card == source || !card.CardData.IsAlive);

        if (source.CardData.HasEffect(SpecialEffect.Healer))
        {
            candidates.RemoveAll(card => card.CardData.CurrentHealth >= card.CardData.MaxHealth);
        }

        return TargetSelector.SelectTargets(source, candidates, source.CardData.TargetRule);
    }

    private static int CalculateDamage(CardEntity attacker, CardEntity defender)
    {
        int damage = attacker.CardData.Power;

        if (defender.isguarded)
        {
            int guardedDamage = damage - damage / 2;
            damage = guardedDamage;
            defender.guardian.TakeDamage(guardedDamage);
        }

        return damage;
    }
}
