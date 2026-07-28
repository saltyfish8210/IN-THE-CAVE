using System.Collections.Generic;
using UnityEngine;

public static class TargetSelector
{
    public static List<CardEntity> SelectTargets(CardEntity source, List<CardEntity> candidates, TargetRule rule)
    {
        if (source == null || candidates == null || candidates.Count == 0)
            return new List<CardEntity>();

        List<CardEntity> aliveTargets = candidates.FindAll(c => c != null && c.CardData != null && c.CardData.IsAlive);
        if (aliveTargets.Count == 0)
            return new List<CardEntity>();

        bool sourceIsFrontRow = source.IsInFrontRow;

        switch (rule)
        {
            case TargetRule.Front:
                return sourceIsFrontRow ? SelectFrontPriority(source, aliveTargets) : SelectFront(aliveTargets);
            case TargetRule.Diagonal:
                return sourceIsFrontRow ? SelectDiagonalPriority(source, aliveTargets) : SelectFront(aliveTargets);
            case TargetRule.FrontRow:
                return SelectFrontRow(aliveTargets);
            case TargetRule.Range:
                return SelectRange(aliveTargets);
            case TargetRule.All:
                return SelectAll(aliveTargets);
            default:
                return SelectFront(aliveTargets);
        }
    }

    private static List<CardEntity> SelectFront(List<CardEntity> candidates)
    {
        List<CardEntity> frontRow = candidates.FindAll(c => c.IsInFrontRow);
        if (frontRow.Count > 0)
            return new List<CardEntity> { frontRow[0] };

        return new List<CardEntity> { candidates[0] };
    }

    private static List<CardEntity> SelectDiagonal(List<CardEntity> candidates)
    {
        List<CardEntity> backRow = candidates.FindAll(c => !c.IsInFrontRow);
        if (backRow.Count > 0)
            return new List<CardEntity> { backRow[0] };

        return new List<CardEntity> { candidates[0] };
    }

    private static List<CardEntity> SelectFrontPriority(CardEntity source, List<CardEntity> candidates)
    {
        int preferredFrontIndex = GetPreferredFrontIndex(source);
        int alternateFrontIndex = preferredFrontIndex == 1 ? 0 : 1;

        CardEntity target = FindFrontTarget(candidates, preferredFrontIndex);
        if (target != null)
            return new List<CardEntity> { target };

        target = FindFrontTarget(candidates, alternateFrontIndex);
        if (target != null)
            return new List<CardEntity> { target };

        target = candidates.Find(c => !c.IsInFrontRow);
        if (target != null)
            return new List<CardEntity> { target };

        return new List<CardEntity>();
    }

    private static List<CardEntity> SelectDiagonalPriority(CardEntity source, List<CardEntity> candidates)
    {
        int preferredFrontIndex = GetPreferredFrontIndex(source);
        int alternateFrontIndex = preferredFrontIndex == 1 ? 0 : 1;

        CardEntity target = FindFrontTarget(candidates, alternateFrontIndex);
        if (target != null)
            return new List<CardEntity> { target };

        target = FindFrontTarget(candidates, preferredFrontIndex);
        if (target != null)
            return new List<CardEntity> { target };

        target = candidates.Find(c => !c.IsInFrontRow);
        if (target != null)
            return new List<CardEntity> { target };

        return new List<CardEntity>();
    }

    private static int GetPreferredFrontIndex(CardEntity source)
    {
        if (source == null)
            return 0;

        return source.positionindex == 1 ? 1 : 0;
    }

    private static CardEntity FindFrontTarget(List<CardEntity> candidates, int positionIndex)
    {
        return candidates.Find(c => c.IsInFrontRow && c.positionindex == positionIndex);
    }

    private static List<CardEntity> SelectFrontRow(List<CardEntity> candidates)
    {
        return candidates.FindAll(c => c.IsInFrontRow);
    }

    private static List<CardEntity> SelectRange(List<CardEntity> candidates)
    {
        List<CardEntity> backRow = candidates.FindAll(c => !c.IsInFrontRow);
        if (backRow.Count > 0)
            return backRow;

        return candidates.FindAll(c => c.IsInFrontRow);
    }

    private static List<CardEntity> SelectAll(List<CardEntity> candidates)
    {
        return candidates;
    }
}
