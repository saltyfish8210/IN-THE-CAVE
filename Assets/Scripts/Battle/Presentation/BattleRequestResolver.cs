using System;
using InTheCave.Battle.Content;
using InTheCave.Battle.Core;
using UnityEngine;

/// <summary>把剧情层写入的 BattleRequest 解析成可用的 BattleSetup。</summary>
public static class BattleRequestResolver
{
    public static BattleSetup Resolve(
        BattleRequest request,
        bool forceDebug,
        string debugEnemyId,
        int debugSeed,
        BattleEnemyCatalogSO catalog = null)
    {
        bool storyMode = !forceDebug
                         && GameState.Instance != null
                         && request != null
                         && !string.IsNullOrEmpty(request.EnemyName);

        BattleSetup setup = new BattleSetup();
        setup.StoryMode = storyMode;

        if (storyMode)
        {
            setup.EnemyName = BattleLocalization.EnemyName(request.EnemyName);
            setup.EnemyId = string.IsNullOrEmpty(request.EnemyId)
                ? BattleContent.DefaultEnemyId
                : request.EnemyId;
            setup.IsFinal = request.IsFinal;
            setup.Seed = request.Seed != 0 ? request.Seed : GenerateSeed();

            bool wasFallback;
            BattleEnemyDefinition definition = ResolveDefinition(setup.EnemyId, catalog, out wasFallback);
            if (wasFallback)
            {
                setup.EnemyId = definition.Id;
            }

            setup.PlayerDeck = BuildPlayerDeck(definition);
            setup.EnemyDeck = new BattleDeck(definition.Deck).ToArray();
            setup.EnemyAiProfile = definition.AiProfile;
        }
        else
        {
            string enemyId = string.IsNullOrEmpty(debugEnemyId)
                ? BattleContent.DefaultEnemyId
                : debugEnemyId;

            bool wasFallback;
            BattleEnemyDefinition definition = ResolveDefinition(enemyId, catalog, out wasFallback);
            setup.EnemyId = definition.Id;
            setup.EnemyName = BattleLocalization.EnemyName(definition.DisplayName);
            setup.IsFinal = false;
            setup.Seed = debugSeed != 0 ? debugSeed : GenerateSeed();
            setup.PlayerDeck = BuildPlayerDeck(definition);
            setup.EnemyDeck = new BattleDeck(definition.Deck).ToArray();
            setup.EnemyAiProfile = definition.AiProfile;

            Debug.LogWarning("[Battle] No story battle request; running debug battle.");
        }

        return setup;
    }

    /// <summary>优先使用策划配置的目录，其次 Core 内置，最后回退到 the stupid。</summary>
    private static BattleEnemyDefinition ResolveDefinition(
        string enemyId,
        BattleEnemyCatalogSO catalog,
        out bool wasFallback)
    {
        wasFallback = false;

        BattleEnemyDefinitionSO so;
        if (catalog != null && catalog.TryGet(enemyId, out so) && so != null)
        {
            BattleDeck deck = new BattleDeck(so.deck);
            if (deck.Count == BattleConfig.Default.DeckSize)
            {
                return so.ToDefinition();
            }

            Debug.LogWarning("[Battle] Enemy '" + enemyId + "' deck must contain exactly "
                             + BattleConfig.Default.DeckSize + " cards; falling back.");
        }

        BattleEnemyDefinition coreDefinition;
        if (BattleContent.TryGetEnemyDefinition(enemyId, out coreDefinition))
        {
            return coreDefinition;
        }

        wasFallback = true;
        Debug.LogWarning("[Battle] Unknown EnemyId '" + enemyId + "', falling back to "
                         + BattleContent.DefaultEnemyId + ".");
        return BattleContent.GetEnemyDefinition(BattleContent.DefaultEnemyId);
    }

    private static CardKind[] BuildPlayerDeck(BattleEnemyDefinition definition)
    {
        CardKind[] deck;

        if (definition != null && definition.HasPlayerDeck)
        {
            BattleDeck special = new BattleDeck(definition.PlayerDeck);
            if (special.Count == BattleConfig.Default.DeckSize)
            {
                deck = special.ToArray();
                ApplyStoryDeckRewards(deck);
                return deck;
            }

            Debug.LogWarning("[Battle] Player deck override for '" + definition.Id
                             + "' must contain exactly " + BattleConfig.Default.DeckSize
                             + " cards; using the default player deck.");
        }

        deck = new BattleDeck(BattleContent.PlayerDeck).ToArray();
        ApplyStoryDeckRewards(deck);
        return deck;
    }

    /// <summary>剧情奖励：悲伤者给出的『坚定』会替换玩家牌组里的一张『佛像』。</summary>
    private static void ApplyStoryDeckRewards(CardKind[] deck)
    {
        if (deck == null
            || GameState.Instance == null
            || GameState.Instance.story == null
            || !GameState.Instance.story.resoluteRewardGranted)
        {
            return;
        }

        // 最终战等特殊牌组本身已经带『坚定』时不再重复替换。
        if (Array.IndexOf(deck, CardKind.Resolute) >= 0)
            return;

        int statueIndex = Array.IndexOf(deck, CardKind.Statue);
        if (statueIndex >= 0)
        {
            deck[statueIndex] = CardKind.Resolute;
        }
        else
        {
            Debug.LogWarning("[Battle] Resolute reward granted, but the player deck has no Statue to replace.");
        }
    }


    private static int GenerateSeed()
    {
        int seed = unchecked((int)DateTime.UtcNow.Ticks);
        return seed == 0 ? 1 : seed;
    }
}
