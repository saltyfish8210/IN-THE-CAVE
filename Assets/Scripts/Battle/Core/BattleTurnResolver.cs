using System;
using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 回合结算管线：Self → Play → CardsRevealed → Matchup。
    /// 每个阶段的效果由 CardEffectCatalog 提供，引擎不感知具体牌种。
    /// </summary>
    public sealed class BattleTurnResolver
    {
        private readonly CardEffectCatalog _effects;
        private readonly BattleConfig _config;
        private readonly CardCatalog _cards;
        private readonly string _enemyDisplayName;

        public BattleTurnResolver(
            CardEffectCatalog effects,
            BattleConfig config,
            CardCatalog cards = null,
            string enemyDisplayName = null)
        {
            _effects = effects ?? throw new ArgumentNullException(nameof(effects));
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _cards = cards ?? CardCatalog.Default;
            _enemyDisplayName = enemyDisplayName ?? string.Empty;
        }

        public TurnOutcome Resolve(
            CardKind playerOriginal,
            CardKind enemyOriginal,
            BattleSideState player,
            BattleSideState enemy,
            BattleRng playerRng,
            BattleRng enemyRng,
            int roundNumber,
            int turnNumber)
        {
            BattleEffectContext context = new BattleEffectContext(
                playerOriginal,
                enemyOriginal,
                roundNumber,
                turnNumber,
                player,
                enemy,
                playerRng,
                enemyRng);

            List<BattleEvent> events = new List<BattleEvent>();

            ResolveSelfStage(context, playerOriginal, enemyOriginal, player, enemy, events, roundNumber, turnNumber);
            ResolvePlayStage(context, playerOriginal, enemyOriginal, player, enemy, events, roundNumber, turnNumber);
            AddCardsRevealed(context, events, roundNumber, turnNumber);
            ResolveMatchupStage(context, player, enemy, events, roundNumber, turnNumber);

            return new TurnOutcome(context.PlayerCard, context.EnemyCard, events);
        }

        private void ResolveSelfStage(
            BattleEffectContext context,
            CardKind playerOriginal,
            CardKind enemyOriginal,
            BattleSideState player,
            BattleSideState enemy,
            List<BattleEvent> events,
            int roundNumber,
            int turnNumber)
        {
            foreach (ICardSelfEffectRule rule in _effects.SelfEffectRules)
            {
                ApplySelfRule(rule, BattleSide.Player, playerOriginal, context);
                ApplySelfRule(rule, BattleSide.Enemy, enemyOriginal, context);
            }

            ApplyApplications(context, player, enemy, events, roundNumber, turnNumber);
            context.ClearApplications();
        }

        private void ResolvePlayStage(
            BattleEffectContext context,
            CardKind playerOriginal,
            CardKind enemyOriginal,
            BattleSideState player,
            BattleSideState enemy,
            List<BattleEvent> events,
            int roundNumber,
            int turnNumber)
        {
            foreach (ICardPlayEffectRule rule in _effects.PlayEffectRules)
            {
                ApplyPlayRule(rule, BattleSide.Player, playerOriginal, context);
                ApplyPlayRule(rule, BattleSide.Enemy, enemyOriginal, context);
            }

            ApplyApplications(context, player, enemy, events, roundNumber, turnNumber);
            context.ClearApplications();

            foreach (CardInteraction interaction in context.Interactions)
            {
                events.Add(new BattleEvent(
                    BattleEventType.CardInteraction,
                    BattleEventVisibility.Public,
                    roundNumber,
                    turnNumber,
                    interaction.Target,
                    interaction.Discarded,
                    interaction.Drawn,
                    ruleId: interaction.RuleId,
                    message: interaction.Message));
            }
            context.ClearInteractions();
        }

        private void ResolveMatchupStage(
            BattleEffectContext context,
            BattleSideState player,
            BattleSideState enemy,
            List<BattleEvent> events,
            int roundNumber,
            int turnNumber)
        {
            foreach (IMatchupRule rule in _effects.MatchupRules)
            {
                if (rule.Matches(context.PlayerCard, context.EnemyCard))
                {
                    rule.Apply(context, context.PlayerCard, context.EnemyCard);
                }
            }

            ApplyApplications(context, player, enemy, events, roundNumber, turnNumber);
            context.ClearApplications();
        }

        private static void ApplySelfRule(
            ICardSelfEffectRule rule,
            BattleSide side,
            CardKind card,
            BattleEffectContext context)
        {
            if (rule.Matches(card))
            {
                rule.Apply(context, side, card);
            }
        }

        private static void ApplyPlayRule(
            ICardPlayEffectRule rule,
            BattleSide side,
            CardKind card,
            BattleEffectContext context)
        {
            if (rule.Matches(card))
            {
                rule.Apply(context, side, card);
            }
        }

        private void ApplyApplications(
            BattleEffectContext context,
            BattleSideState player,
            BattleSideState enemy,
            List<BattleEvent> events,
            int roundNumber,
            int turnNumber)
        {
            if (context.Applications.Count == 0)
            {
                return;
            }

            TurnResolution resolution = new TurnResolution(context.Applications);

            int playerHopeBefore = player.Hope;
            int playerFaithBefore = player.Faith;
            int enemyHopeBefore = enemy.Hope;
            int enemyFaithBefore = enemy.Faith;

            ResourceChange playerChange = BattleResourceRules.Apply(
                player.Hope, player.Faith,
                resolution.PlayerHopeDelta, resolution.PlayerFaithDelta, _config);
            ResourceChange enemyChange = BattleResourceRules.Apply(
                enemy.Hope, enemy.Faith,
                resolution.EnemyHopeDelta, resolution.EnemyFaithDelta, _config);

            player.Hope = playerChange.Hope;
            player.Faith = playerChange.Faith;
            enemy.Hope = enemyChange.Hope;
            enemy.Faith = enemyChange.Faith;

            // 同一条规则可能产生多个增量（例如双方各 -1 FAITH），
            // 日志只应描述一次，避免重复整行。
            HashSet<string> loggedRules = new HashSet<string>();
            foreach (RuleApplication application in context.Applications)
            {
                if (!string.IsNullOrEmpty(application.RuleId) && !loggedRules.Add(application.RuleId))
                {
                    continue;
                }

                events.Add(new BattleEvent(
                    BattleEventType.RuleApplied,
                    BattleEventVisibility.Public,
                    roundNumber,
                    turnNumber,
                    application.Target,
                    hopeDelta: application.HopeDelta,
                    faithDelta: application.FaithDelta,
                    ruleId: application.RuleId));
            }

            AddResourceEvents(
                BattleSide.Player, playerChange, player,
                playerHopeBefore, playerFaithBefore, events, roundNumber, turnNumber);
            AddResourceEvents(
                BattleSide.Enemy, enemyChange, enemy,
                enemyHopeBefore, enemyFaithBefore, events, roundNumber, turnNumber);
        }

        private void AddCardsRevealed(
            BattleEffectContext context,
            List<BattleEvent> events,
            int roundNumber,
            int turnNumber)
        {
            events.Add(new BattleEvent(
                BattleEventType.CardsRevealed,
                BattleEventVisibility.Public,
                roundNumber,
                turnNumber,
                BattleSide.Player,
                context.PlayerCard,
                context.EnemyCard,
                message: "You played " + BattleText.KindName(context.PlayerCard, _cards) +
                         ", enemy played " + BattleText.KindName(context.EnemyCard, _cards) + "."));
        }

        private void AddResourceEvents(
            BattleSide side,
            ResourceChange change,
            BattleSideState state,
            int hopeBefore,
            int faithBefore,
            List<BattleEvent> events,
            int roundNumber,
            int turnNumber)
        {
            BattleResourceEventWriter.Append(
                events,
                side,
                state,
                change,
                hopeBefore,
                faithBefore,
                _config,
                _enemyDisplayName,
                roundNumber,
                turnNumber);
        }
    }
}
