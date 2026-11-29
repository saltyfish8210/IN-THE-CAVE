using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 新战斗引擎：每局发 3 张、双方手牌公开、秘密锁定顺序、逐对结算。
    /// 纯 C#，不依赖 UnityEngine。
    /// </summary>
    public sealed class BattleEngine
    {
        private readonly ReadOnlyCollection<CardKind> _playerDeckTemplate;
        private readonly ReadOnlyCollection<CardKind> _enemyDeckTemplate;
        private readonly BattleRng _playerRng;
        private readonly BattleRng _enemyRng;
        private readonly BattleDealer _dealer;
        private readonly CardEffectRegistry _effects;
        private readonly List<BattleEvent> _log = new List<BattleEvent>();
        private readonly ReadOnlyCollection<BattleEvent> _readOnlyLog;
        private readonly List<PairResolution> _pairs = new List<PairResolution>();
        private readonly ReadOnlyCollection<PairResolution> _readOnlyPairs;

        private int _nextPairIndex;
        private int _playerResolutePlays;
        private int _enemyResolutePlays;

        public BattleEngine(
            BattleConfig config,
            int seed,
            IEnumerable<CardKind> playerDeck,
            IEnumerable<CardKind> enemyDeck,
            string enemyDisplayName = null,
            CardCatalog cards = null,
            CardEffectRegistry effects = null)
            : this(config, seed, playerDeck, enemyDeck, effects, null, enemyDisplayName, cards)
        {
        }

        internal BattleEngine(
            BattleConfig config,
            int seed,
            IEnumerable<CardKind> playerDeck,
            IEnumerable<CardKind> enemyDeck,
            CardEffectRegistry effects,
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
            _effects = effects ?? CardEffectRegistry.Default;

            _playerDeckTemplate = new List<CardKind>(playerDeck).AsReadOnly();
            _enemyDeckTemplate = new List<CardKind>(enemyDeck).AsReadOnly();

            if (_playerDeckTemplate.Count != Config.DeckSize)
            {
                throw new ArgumentException(
                    "Player deck must contain exactly " + Config.DeckSize + " cards.",
                    nameof(playerDeck));
            }
            if (_enemyDeckTemplate.Count != Config.DeckSize)
            {
                throw new ArgumentException(
                    "Enemy deck must contain exactly " + Config.DeckSize + " cards.",
                    nameof(enemyDeck));
            }

            _playerRng = BattleRng.Derive(seed, 1);
            _enemyRng = BattleRng.Derive(seed, 2);
            _readOnlyLog = _log.AsReadOnly();
            _readOnlyPairs = _pairs.AsReadOnly();
            _dealer = dealer ?? new BattleDealer(Config);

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

        public BattleConfig Config { get; }
        public int Seed { get; }
        public string EnemyDisplayName { get; }
        public CardCatalog Cards { get; }
        public CardEffectRegistry Effects { get { return _effects; } }
        public BattlePhase Phase { get; private set; }
        public BattleOutcome Outcome { get; private set; }
        public int RoundNumber { get; private set; }
        public int PairNumber { get { return Math.Min(_nextPairIndex + 1, Config.HandSize); } }
        public BattleSideState Player { get; }
        public BattleSideState Enemy { get; }
        public int PlayerResolutePlays { get { return _playerResolutePlays; } }
        public int EnemyResolutePlays { get { return _enemyResolutePlays; } }
        public IReadOnlyList<BattleEvent> Log { get { return _readOnlyLog; } }
        public IReadOnlyList<PairResolution> ResolvedPairs { get { return _readOnlyPairs; } }
        public bool AreOrdersRevealed
        {
            get { return Player.HasLockedOrder && Enemy.HasLockedOrder; }
        }

        public event Action<BattleEvent> EventRaised;

        public void StartBattle()
        {
            if (Phase != BattlePhase.NotStarted)
            {
                return;
            }

            Outcome = BattleOutcome.None;
            RoundNumber = 1;
            _playerResolutePlays = 0;
            _enemyResolutePlays = 0;
            Raise(new BattleEvent(
                BattleEventType.BattleStarted,
                round: RoundNumber,
                message: "Battle started (seed " + Seed + ")."));
            BeginRound();
        }

        public bool CanLockOrder(BattleSide side)
        {
            BattleSideState state = GetSideState(side);
            return Phase == BattlePhase.OrderChoose
                   && state.HandCount > 0
                   && !state.HasLockedOrder;
        }

        public bool TryLockOrder(BattleSide side, IReadOnlyList<int> order)
        {
            if (!CanLockOrder(side))
            {
                return false;
            }

            BattleSideState state = GetSideState(side);
            if (!BattleOrder.IsValid(order, state.HandCount))
            {
                return false;
            }

            state.SetOrder(order is int[] array ? (int[])array.Clone() : ToArray(order));

            Raise(new BattleEvent(
                BattleEventType.OrderLocked,
                side == BattleSide.Player ? BattleEventVisibility.PlayerOnly : BattleEventVisibility.EnemyOnly,
                RoundNumber,
                1,
                side,
                message: BattleText.SideName(side, EnemyDisplayName) + " locked an order."));

            if (Player.HasLockedOrder && Enemy.HasLockedOrder)
            {
                SetPhase(BattlePhase.OrdersRevealed);
                Raise(new BattleEvent(
                    BattleEventType.OrdersRevealed,
                    BattleEventVisibility.Public,
                    RoundNumber,
                    1,
                    message: "Both orders are locked. You: " + OrderText(BattleSide.Player)
                             + " | " + EnemyLabel + ": " + OrderText(BattleSide.Enemy) + "."));
            }

            return true;
        }

        public IReadOnlyList<int> GetRevealedOrder(BattleSide side)
        {
            if (!AreOrdersRevealed)
            {
                return null;
            }
            return BattleOrder.Copy(GetSideState(side).OrderIndices);
        }

        public bool CanResolveNextPair
        {
            get
            {
                return (Phase == BattlePhase.OrdersRevealed || Phase == BattlePhase.PairResolved)
                       && Outcome == BattleOutcome.None
                       && AreOrdersRevealed
                       && _nextPairIndex < Config.HandSize;
            }
        }

        public bool CanBeginNextRound
        {
            get { return Phase == BattlePhase.RoundEnd && Outcome == BattleOutcome.None; }
        }

        public PairResolution ResolveNextPair()
        {
            if (!CanResolveNextPair)
            {
                throw new InvalidOperationException(
                    "ResolveNextPair requires locked orders, an active battle, and remaining pairs.");
            }

            int pairNumber = _nextPairIndex + 1;
            BattleSideState player = Player;
            BattleSideState enemy = Enemy;
            CardKind playerCard = player.CardForPair(_nextPairIndex);
            CardKind enemyCard = enemy.CardForPair(_nextPairIndex);

            PairResolution resolution = PairResolutionRules.Resolve(
                pairNumber,
                playerCard,
                enemyCard,
                player.Hope,
                player.Faith,
                enemy.Hope,
                enemy.Faith,
                _playerResolutePlays,
                _enemyResolutePlays,
                Config,
                Cards,
                _effects);

            if (playerCard == CardKind.Resolute) _playerResolutePlays++;
            if (enemyCard == CardKind.Resolute) _enemyResolutePlays++;

            player.Hope = resolution.PlayerHopeAfter;
            player.Faith = resolution.PlayerFaithAfter;
            enemy.Hope = resolution.EnemyHopeAfter;
            enemy.Faith = resolution.EnemyFaithAfter;

            _pairs.Add(resolution);
            _nextPairIndex++;

            Raise(new BattleEvent(
                BattleEventType.PairResolved,
                BattleEventVisibility.Public,
                RoundNumber,
                pairNumber,
                BattleSide.Player,
                playerCard,
                enemyCard,
                message: PairResolutionFormatter.Format(
                    resolution, Cards, Config, EnemyDisplayName, RoundNumber)));

            RaiseResourceEvents(resolution, pairNumber);

            Outcome = BattleOutcomeRules.Determine(player.Hope, enemy.Hope);
            if (Outcome != BattleOutcome.None)
            {
                SetPhase(BattlePhase.BattleEnded);
                Raise(new BattleEvent(
                    BattleEventType.BattleEnded,
                    BattleEventVisibility.Public,
                    RoundNumber,
                    pairNumber,
                    outcome: Outcome));
                return resolution;
            }

            if (_nextPairIndex >= Config.HandSize)
            {
                SetPhase(BattlePhase.RoundEnd);
                Raise(new BattleEvent(
                    BattleEventType.RoundEnded,
                    BattleEventVisibility.Public,
                    RoundNumber,
                    pairNumber,
                    message: "Round " + RoundNumber + " complete."));
            }
            else
            {
                SetPhase(BattlePhase.PairResolved);
            }

            return resolution;
        }

        public void BeginNextRound()
        {
            if (!CanBeginNextRound)
            {
                return;
            }

            RoundNumber++;
            BeginRound();
        }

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
                PairNumber,
                outcome: outcome));
            return true;
        }

        public IReadOnlyList<CardKind> GetHand(BattleSide side)
        {
            return GetSideState(side).Hand;
        }

        public IReadOnlyList<CardKind> GetUnusedCards(BattleSide side)
        {
            return GetSideState(side).Unused;
        }

        public IReadOnlyList<CardKind> GetDeckComposition(BattleSide side)
        {
            return side == BattleSide.Player ? _playerDeckTemplate : _enemyDeckTemplate;
        }

        public BattleSideState GetSideState(BattleSide side)
        {
            return side == BattleSide.Player ? Player : Enemy;
        }

        public BattleAiView CreateAiView(BattleSide side)
        {
            BattleSide opponentSide = side == BattleSide.Player ? BattleSide.Enemy : BattleSide.Player;
            BattleSideState own = GetSideState(side);
            BattleSideState opponent = GetSideState(opponentSide);

            return new BattleAiView(
                side,
                RoundNumber,
                own.Hand,
                opponent.Hand,
                own.Hope,
                own.Faith,
                opponent.Hope,
                opponent.Faith,
                GetDeckComposition(side),
                GetDeckComposition(opponentSide),
                side == BattleSide.Player ? _playerResolutePlays : _enemyResolutePlays,
                side == BattleSide.Player ? _enemyResolutePlays : _playerResolutePlays);
        }

        public BattleOrderContext CreateOrderContext(BattleSide side)
        {
            BattleSide opponentSide = side == BattleSide.Player ? BattleSide.Enemy : BattleSide.Player;
            BattleSideState own = GetSideState(side);
            BattleSideState opponent = GetSideState(opponentSide);

            return new BattleOrderContext(
                side,
                RoundNumber,
                Config.HandSize,
                Config.MaxHope,
                Config.MaxFaith,
                own.Hope,
                own.Faith,
                opponent.Hope,
                opponent.Faith,
                own.Hand,
                opponent.Hand,
                GetDeckComposition(side),
                GetDeckComposition(opponentSide),
                side == BattleSide.Player ? _playerResolutePlays : _enemyResolutePlays,
                side == BattleSide.Player ? _enemyResolutePlays : _playerResolutePlays);
        }

        private void BeginRound()
        {
            Player.ResetForRound();
            Enemy.ResetForRound();
            _dealer.Deal(Player, _playerDeckTemplate, _playerRng);
            _dealer.Deal(Enemy, _enemyDeckTemplate, _enemyRng);
            _nextPairIndex = 0;
            _pairs.Clear();
            SetPhase(BattlePhase.OrderChoose);

            Raise(new BattleEvent(
                BattleEventType.RoundStarted,
                BattleEventVisibility.Public,
                RoundNumber,
                1,
                message: "Round " + RoundNumber + " started."));

            Raise(new BattleEvent(
                BattleEventType.HandsDealt,
                BattleEventVisibility.Public,
                RoundNumber,
                1,
                message: "Hands revealed — You: " + SequenceText(Player.Hand)
                         + " | " + EnemyLabel + ": " + SequenceText(Enemy.Hand) + "."));
        }

        private void RaiseResourceEvents(PairResolution resolution, int pairNumber)
        {
            List<BattleEvent> events = new List<BattleEvent>();

            BattleResourceEventWriter.Append(
                events,
                BattleSide.Player,
                Player,
                resolution.PlayerChange,
                resolution.PlayerHopeBefore,
                resolution.PlayerFaithBefore,
                Config,
                EnemyDisplayName,
                RoundNumber,
                pairNumber);

            BattleResourceEventWriter.Append(
                events,
                BattleSide.Enemy,
                Enemy,
                resolution.EnemyChange,
                resolution.EnemyHopeBefore,
                resolution.EnemyFaithBefore,
                Config,
                EnemyDisplayName,
                RoundNumber,
                pairNumber);

            foreach (BattleEvent battleEvent in events)
            {
                Raise(battleEvent);
            }
        }

        private string OrderText(BattleSide side)
        {
            BattleSideState state = GetSideState(side);
            if (!state.HasLockedOrder) return "???";

            List<string> cards = new List<string>();
            for (int i = 0; i < state.OrderIndices.Length; i++)
            {
                cards.Add(BattleText.KindName(state.HandList[state.OrderIndices[i]], Cards));
            }
            return string.Join(", ", cards.ToArray());
        }

        private string SequenceText(IReadOnlyList<CardKind> cards)
        {
            List<string> names = new List<string>();
            for (int i = 0; i < cards.Count; i++)
            {
                names.Add(BattleText.KindName(cards[i], Cards));
            }
            return string.Join(", ", names.ToArray());
        }

        private string EnemyLabel
        {
            get { return string.IsNullOrEmpty(EnemyDisplayName) ? "Enemy" : EnemyDisplayName; }
        }

        private static int[] ToArray(IReadOnlyList<int> order)
        {
            int[] copy = new int[order.Count];
            for (int i = 0; i < order.Count; i++)
            {
                copy[i] = order[i];
            }
            return copy;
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
