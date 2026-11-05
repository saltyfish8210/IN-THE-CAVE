using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 新战斗的规则引擎：发牌、出牌、结算、下一局。
    /// 纯 C#，不依赖 UnityEngine，随机全部走 BattleRng。
    /// </summary>
    public sealed class BattleEngine
    {
        private readonly ReadOnlyCollection<CardKind> _playerDeckTemplate;
        private readonly ReadOnlyCollection<CardKind> _enemyDeckTemplate;
        private readonly BattleRng _playerRng;
        private readonly BattleRng _enemyRng;
        private readonly BattleDealer _dealer;
        private readonly BattleTurnResolver _turnResolver;
        private readonly List<BattleEvent> _log = new List<BattleEvent>();
        private readonly ReadOnlyCollection<BattleEvent> _readOnlyLog;

        public BattleEngine(
            BattleConfig config,
            int seed,
            IEnumerable<CardKind> playerDeck,
            IEnumerable<CardKind> enemyDeck,
            string enemyDisplayName = null,
            CardCatalog cards = null)
            : this(config, seed, playerDeck, enemyDeck,
                   CardEffectCatalog.Default, null, enemyDisplayName, cards)
        {
        }

        internal BattleEngine(
            BattleConfig config,
            int seed,
            IEnumerable<CardKind> playerDeck,
            IEnumerable<CardKind> enemyDeck,
            CardEffectCatalog effects,
            BattleDealer dealer,
            string enemyDisplayName = null,
            CardCatalog cards = null)
        {
            if (playerDeck == null) throw new ArgumentNullException(nameof(playerDeck));
            if (enemyDeck == null) throw new ArgumentNullException(nameof(enemyDeck));

            Config = config ?? BattleConfig.Default;
            Seed = seed;
            EnemyDisplayName = enemyDisplayName ?? string.Empty;
            Cards = cards ?? CardCatalog.Default;

            _playerDeckTemplate = new List<CardKind>(playerDeck).AsReadOnly();
            _enemyDeckTemplate = new List<CardKind>(enemyDeck).AsReadOnly();

            if (_playerDeckTemplate.Count < Config.MinDeckSize)
            {
                throw new ArgumentException(
                    "Player deck must contain at least " + Config.MinDeckSize + " cards.", nameof(playerDeck));
            }
            if (_enemyDeckTemplate.Count < Config.MinDeckSize)
            {
                throw new ArgumentException(
                    "Enemy deck must contain at least " + Config.MinDeckSize + " cards.", nameof(enemyDeck));
            }

            _playerRng = BattleRng.Derive(seed, 1);
            _enemyRng = BattleRng.Derive(seed, 2);
            _readOnlyLog = _log.AsReadOnly();
            _dealer = dealer ?? new BattleDealer(Config);
            _turnResolver = new BattleTurnResolver(
                effects ?? CardEffectCatalog.Default, Config, Cards, EnemyDisplayName);

            Player = new BattleSideState(BattleSide.Player)
            {
                Hope = Config.StartingHope,
                Faith = Config.StartingFaith
            };
            Enemy = new BattleSideState(BattleSide.Enemy)
            {
                Hope = Config.StartingHope,
                Faith = Config.StartingFaith
            };
        }

        public BattleConfig Config { get; private set; }
        public int Seed { get; private set; }

        /// <summary>日志中显示给玩家的敌人名字；为空时回退成 "Enemy"。</summary>
        public string EnemyDisplayName { get; private set; }

        /// <summary>本场战斗使用的卡牌目录（名字/AI 角色）；默认是代码内置目录。</summary>
        public CardCatalog Cards { get; private set; }
        public BattlePhase Phase { get; private set; }
        public BattleOutcome Outcome { get; private set; }
        public int RoundNumber { get; private set; }
        public int TurnNumber { get; private set; }
        public BattleSideState Player { get; private set; }
        public BattleSideState Enemy { get; private set; }
        public IReadOnlyList<BattleEvent> Log { get { return _readOnlyLog; } }

        public event Action<BattleEvent> EventRaised;

        public void StartBattle()
        {
            if (Phase != BattlePhase.NotStarted)
            {
                return;
            }

            Outcome = BattleOutcome.None;
            RoundNumber = 1;
            Raise(new BattleEvent(
                BattleEventType.BattleStarted,
                round: RoundNumber,
                message: "Battle started (seed " + Seed + ")."));

            BeginRound();
        }

        public bool CanCommitCard(BattleSide side, int handIndex)
        {
            BattleSideState state = GetSideState(side);
            return Phase == BattlePhase.TurnChoose
                   && !state.PendingCard.HasValue
                   && handIndex >= 0
                   && handIndex < state.HandList.Count;
        }

        /// <summary>
        /// 原子提交双方出牌：先校验两张牌，再按玩家→敌人顺序提交，保持 CardCommitted 日志顺序。
        /// 任一校验失败则不产生任何状态变更。
        /// </summary>
        public bool TryCommitBoth(int playerHandIndex, int enemyHandIndex)
        {
            if (!CanCommitCard(BattleSide.Player, playerHandIndex)
                || !CanCommitCard(BattleSide.Enemy, enemyHandIndex))
            {
                return false;
            }

            return CommitCard(BattleSide.Player, playerHandIndex)
                   && CommitCard(BattleSide.Enemy, enemyHandIndex);
        }

        public bool CommitCard(BattleSide side, int handIndex)
        {
            BattleSideState state = GetSideState(side);
            if (Phase != BattlePhase.TurnChoose || state.PendingCard.HasValue)
            {
                return false;
            }
            if (handIndex < 0 || handIndex >= state.HandList.Count)
            {
                return false;
            }

            CardKind card = state.HandList[handIndex];
            state.HandList.RemoveAt(handIndex);
            state.PendingCard = card;

            Raise(new BattleEvent(
                BattleEventType.CardCommitted,
                side == BattleSide.Player ? BattleEventVisibility.PlayerOnly : BattleEventVisibility.EnemyOnly,
                RoundNumber,
                TurnNumber,
                side,
                card));

            if (Player.PendingCard.HasValue && Enemy.PendingCard.HasValue)
            {
                SetPhase(BattlePhase.TurnReveal);
            }

            return true;
        }

        public TurnResult ResolveTurn()
        {
            if (Phase != BattlePhase.TurnReveal ||
                !Player.PendingCard.HasValue || !Enemy.PendingCard.HasValue)
            {
                throw new InvalidOperationException("ResolveTurn requires both sides to have committed a card.");
            }

            CardKind playerOriginal = Player.PendingCard.Value;
            CardKind enemyOriginal = Enemy.PendingCard.Value;

            TurnOutcome outcome = _turnResolver.Resolve(
                playerOriginal,
                enemyOriginal,
                Player,
                Enemy,
                _playerRng,
                _enemyRng,
                RoundNumber,
                TurnNumber);

            foreach (BattleEvent battleEvent in outcome.Events)
            {
                Raise(battleEvent);
            }

            Player.PlayedList.Add(outcome.PlayerCard);
            Enemy.PlayedList.Add(outcome.EnemyCard);
            Player.PendingCard = null;
            Enemy.PendingCard = null;

            Outcome = DetermineOutcome();
            SetPhase(BattlePhase.TurnResolved);

            Raise(new BattleEvent(
                BattleEventType.TurnResolved,
                BattleEventVisibility.Public,
                RoundNumber,
                TurnNumber,
                outcome: Outcome));

            return new TurnResult(outcome.PlayerCard, outcome.EnemyCard);
        }

        public void Continue()
        {
            if (Phase != BattlePhase.TurnResolved)
            {
                return;
            }

            if (Outcome != BattleOutcome.None)
            {
                SetPhase(BattlePhase.BattleEnded);
                Raise(new BattleEvent(
                    BattleEventType.BattleEnded,
                    BattleEventVisibility.Public,
                    RoundNumber,
                    TurnNumber,
                    outcome: Outcome));
                return;
            }

            if (TurnNumber >= Config.TurnsPerRound)
            {
                ApplyRoundEndFaithLoss();

                if (Outcome != BattleOutcome.None)
                {
                    SetPhase(BattlePhase.BattleEnded);
                    Raise(new BattleEvent(
                        BattleEventType.BattleEnded,
                        BattleEventVisibility.Public,
                        RoundNumber,
                        TurnNumber,
                        outcome: Outcome));
                    return;
                }

                SetPhase(BattlePhase.RoundEnd);
                Raise(new BattleEvent(
                    BattleEventType.RoundEnded,
                    BattleEventVisibility.Public,
                    RoundNumber,
                    TurnNumber,
                    message: "Round " + RoundNumber + " complete."));
                return;
            }

            TurnNumber++;
            SetPhase(BattlePhase.TurnChoose);
            Raise(new BattleEvent(
                BattleEventType.TurnStarted,
                BattleEventVisibility.Public,
                RoundNumber,
                TurnNumber));
        }

        private void ApplyRoundEndFaithLoss()
        {
            int loss = Config.RoundEndFaithLoss;
            if (loss <= 0)
            {
                return;
            }

            Raise(new BattleEvent(
                BattleEventType.RoundEndFaithLoss,
                BattleEventVisibility.Public,
                RoundNumber,
                TurnNumber,
                message: "Round " + RoundNumber + " ended — both sides lose " + loss + " FAITH."));

            ApplyRoundEndFaithLossToSide(Player, loss);
            ApplyRoundEndFaithLossToSide(Enemy, loss);
            Outcome = DetermineOutcome();
        }

        private void ApplyRoundEndFaithLossToSide(BattleSideState state, int loss)
        {
            int hopeBefore = state.Hope;
            int faithBefore = state.Faith;
            ResourceChange change = BattleResourceRules.Apply(
                state.Hope, state.Faith, 0, -loss, Config);
            state.Hope = change.Hope;
            state.Faith = change.Faith;

            List<BattleEvent> events = new List<BattleEvent>();
            BattleResourceEventWriter.Append(
                events,
                state.Side,
                state,
                change,
                hopeBefore,
                faithBefore,
                Config,
                EnemyDisplayName,
                RoundNumber,
                TurnNumber);

            foreach (BattleEvent battleEvent in events)
            {
                Raise(battleEvent);
            }
        }

        public void BeginNextRound()
        {
            if (Phase != BattlePhase.RoundEnd)
            {
                return;
            }

            RoundNumber++;
            BeginRound();
        }

        public IReadOnlyList<CardKind> GetHand(BattleSide side)
        {
            return GetSideState(side).Hand;
        }

        public IReadOnlyList<CardKind> GetDeckComposition(BattleSide side)
        {
            return side == BattleSide.Player ? _playerDeckTemplate : _enemyDeckTemplate;
        }

        public IReadOnlyList<CardKind> GetPlayedCards(BattleSide side)
        {
            return GetSideState(side).Played;
        }

        public IReadOnlyList<CardKind> GetPublicDiscards(BattleSide side)
        {
            return GetSideState(side).Discard;
        }

        public BattleSideState GetSideState(BattleSide side)
        {
            return side == BattleSide.Player ? Player : Enemy;
        }

        /// <summary>构造给本地 AI 的公开信息快照。</summary>
        public BattleAiView CreateAiView(BattleSide side)
        {
            BattleSide opponentSide = side == BattleSide.Player ? BattleSide.Enemy : BattleSide.Player;
            BattleSideState own = GetSideState(side);

            return new BattleAiView(
                own.Hand,
                GetDeckComposition(opponentSide),
                GetPlayedCards(opponentSide),
                GetPublicDiscards(opponentSide));
        }

        /// <summary>构造给外部 AI（DeepSeek）的完整上下文。</summary>
        public BattleDecisionContext CreateDecisionContext(BattleSide side)
        {
            BattleSide opponentSide = side == BattleSide.Player ? BattleSide.Enemy : BattleSide.Player;
            BattleSideState own = GetSideState(side);
            BattleSideState opponent = GetSideState(opponentSide);

            return new BattleDecisionContext
            {
                Side = side,
                RoundNumber = RoundNumber,
                TurnNumber = TurnNumber,
                TurnsPerRound = Config.TurnsPerRound,
                OwnHope = own.Hope,
                OwnFaith = own.Faith,
                OpponentHope = opponent.Hope,
                OpponentFaith = opponent.Faith,
                OwnHand = own.Hand,
                OwnDeck = GetDeckComposition(side),
                OwnPlayed = own.Played,
                OwnDiscards = own.Discard,
                OwnDrawPileCount = own.DrawPileCount,
                OpponentDeck = GetDeckComposition(opponentSide),
                OpponentPlayed = opponent.Played,
                OpponentDiscards = opponent.Discard,
                OpponentHandCount = opponent.HandCount,
                OwnDrawPile = own.DrawPile,
                OpponentHand = opponent.Hand,
                OpponentDrawPile = opponent.DrawPile
            };
        }

        private void BeginRound()
        {
            Player.ResetForRound();
            Enemy.ResetForRound();
            _dealer.Deal(Player, _playerDeckTemplate, _playerRng);
            _dealer.Deal(Enemy, _enemyDeckTemplate, _enemyRng);
            TurnNumber = 1;
            SetPhase(BattlePhase.TurnChoose);

            Raise(new BattleEvent(
                BattleEventType.RoundStarted,
                BattleEventVisibility.Public,
                RoundNumber,
                TurnNumber,
                message: "Round " + RoundNumber + " started."));

            Raise(new BattleEvent(
                BattleEventType.HandDealt,
                BattleEventVisibility.PlayerOnly,
                RoundNumber,
                TurnNumber,
                BattleSide.Player,
                message: "You were dealt " + Config.HandSize + " cards."));

            Raise(new BattleEvent(
                BattleEventType.HandDealt,
                BattleEventVisibility.EnemyOnly,
                RoundNumber,
                TurnNumber,
                BattleSide.Enemy,
                message: "Enemy was dealt " + Config.HandSize + " cards."));

            Raise(new BattleEvent(
                BattleEventType.TurnStarted,
                BattleEventVisibility.Public,
                round: RoundNumber,
                turn: TurnNumber));
        }

        /// <summary>测试/调试用：直接设置结果并结束战斗。已在战斗结束或未开始时返回 false。</summary>
        public bool ForceOutcome(BattleOutcome outcome)
        {
            if (Phase == BattlePhase.NotStarted || Phase == BattlePhase.BattleEnded
                || outcome == BattleOutcome.None)
            {
                return false;
            }

            Outcome = outcome;
            SetPhase(BattlePhase.BattleEnded);
            Raise(new BattleEvent(
                BattleEventType.BattleEnded,
                BattleEventVisibility.Public,
                RoundNumber,
                TurnNumber,
                outcome: outcome));
            return true;
        }

        private BattleOutcome DetermineOutcome()
        {
            bool playerDead = Player.Hope <= 0 && Player.Faith <= 0;
            bool enemyDead = Enemy.Hope <= 0 && Enemy.Faith <= 0;

            if (playerDead && enemyDead) return BattleOutcome.Draw;
            if (playerDead) return BattleOutcome.EnemyWin;
            if (enemyDead) return BattleOutcome.PlayerWin;
            return BattleOutcome.None;
        }

        private void Raise(BattleEvent battleEvent)
        {
            _log.Add(battleEvent);
            Action<BattleEvent> handler = EventRaised;
            if (handler != null)
            {
                handler(battleEvent);
            }
        }

        private void SetPhase(BattlePhase phase)
        {
            Phase = phase;
        }
    }
}
