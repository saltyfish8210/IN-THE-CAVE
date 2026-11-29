using System.Collections.Generic;
using InTheCave.Battle.Core;

namespace InTheCave.Battle.Tests
{
    internal static class BattleFixtures
    {
        public static readonly CardKind[] PlayerDeck =
        {
            CardKind.Person, CardKind.Person,
            CardKind.Statue, CardKind.Statue,
            CardKind.Corpse
        };

        public static readonly CardKind[] EnemyDeck =
        {
            CardKind.Person, CardKind.Person,
            CardKind.Statue, CardKind.Statue,
            CardKind.Fool
        };

        public static BattleConfig Config { get { return BattleConfig.Default; } }
        public static CardCatalog Cards { get { return CardCatalog.Default; } }
        public static CardEffectRegistry Effects { get { return CardEffectRegistry.Default; } }

        public static BattleEngine CreateEngine(int seed = 12345)
        {
            return new BattleEngine(
                BattleConfig.Default,
                seed,
                PlayerDeck,
                EnemyDeck,
                "The Stupid",
                CardCatalog.Default,
                CardEffectRegistry.Default);
        }

        public static BattleEngine CreateEngineWithDeal(
            CardKind[] playerHand,
            CardKind[] playerUnused,
            CardKind[] enemyHand,
            CardKind[] enemyUnused,
            int seed = 12345,
            BattleConfig config = null)
        {
            return new BattleEngine(
                config ?? BattleConfig.Default,
                seed,
                PlayerDeck,
                EnemyDeck,
                CardEffectRegistry.Default,
                new FixedBattleDealer(playerHand, playerUnused, enemyHand, enemyUnused),
                "The Stupid",
                CardCatalog.Default);
        }

        public static bool LockIdentity(BattleEngine engine)
        {
            return engine.TryLockOrder(BattleSide.Player, new[] { 0, 1, 2 })
                   && engine.TryLockOrder(BattleSide.Enemy, new[] { 0, 1, 2 });
        }

        public static void ResolveAll(BattleEngine engine)
        {
            while (engine.CanResolveNextPair)
            {
                engine.ResolveNextPair();
            }
        }

        public static void PlayRound(BattleEngine engine)
        {
            LockIdentity(engine);
            ResolveAll(engine);
        }

        public static CardKind[] Repeat(CardKind kind, int count)
        {
            CardKind[] result = new CardKind[count];
            for (int i = 0; i < count; i++) result[i] = kind;
            return result;
        }
    }

    internal sealed class FixedBattleDealer : BattleDealer
    {
        private readonly CardKind[] _playerHand;
        private readonly CardKind[] _playerUnused;
        private readonly CardKind[] _enemyHand;
        private readonly CardKind[] _enemyUnused;

        public FixedBattleDealer(
            CardKind[] playerHand,
            CardKind[] playerUnused,
            CardKind[] enemyHand,
            CardKind[] enemyUnused)
            : base(BattleConfig.Default)
        {
            _playerHand = playerHand;
            _playerUnused = playerUnused;
            _enemyHand = enemyHand;
            _enemyUnused = enemyUnused;
        }

        internal override void Deal(
            BattleSideState state,
            IReadOnlyList<CardKind> template,
            BattleRng rng)
        {
            if (state.Side == BattleSide.Player)
            {
                state.HandList.AddRange(_playerHand);
                state.UnusedList.AddRange(_playerUnused);
            }
            else
            {
                state.HandList.AddRange(_enemyHand);
                state.UnusedList.AddRange(_enemyUnused);
            }
        }
    }
}
