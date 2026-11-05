using System.Collections.Generic;
using InTheCave.Battle.Core;

namespace InTheCave.Battle.Tests
{
    /// <summary>共享测试构造，避免每个测试文件重复 CreateEngine/Repeat/Confirm。</summary>
    internal static class BattleFixtures
    {
        public static CardKind[] Repeat(CardKind kind, int count)
        {
            CardKind[] cards = new CardKind[count];
            for (int i = 0; i < count; i++) cards[i] = kind;
            return cards;
        }

        public static BattleEngine CreateEngine(int seed = 12345)
        {
            return new BattleEngine(
                BattleConfig.Default,
                seed,
                BattleContent.PlayerDeck,
                BattleContent.GetEnemyDefinition("the stupid").Deck);
        }

        /// <summary>用固定手牌/牌堆创建引擎，替代 500 次 seed 搜索。</summary>
        public static BattleEngine CreateEngineWithDeal(
            CardKind[] playerHand,
            CardKind[] playerDraw,
            CardKind[] enemyHand,
            CardKind[] enemyDraw,
            int seed = 12345)
        {
            CardKind[] playerDeck = Concat(playerHand, playerDraw);
            CardKind[] enemyDeck = Concat(enemyHand, enemyDraw);

            FixedBattleDealer dealer = new FixedBattleDealer(
                BattleConfig.Default, playerHand, playerDraw, enemyHand, enemyDraw);

            return new BattleEngine(
                BattleConfig.Default,
                seed,
                playerDeck,
                enemyDeck,
                CardEffectCatalog.Default,
                dealer);
        }

        public static void PlayTurn(BattleEngine engine)
        {
            engine.CommitCard(BattleSide.Player, 0);
            engine.CommitCard(BattleSide.Enemy, 0);
            engine.ResolveTurn();
            engine.Continue();
        }

        private static CardKind[] Concat(CardKind[] first, CardKind[] second)
        {
            List<CardKind> cards = new List<CardKind>(first.Length + second.Length);
            cards.AddRange(first);
            cards.AddRange(second);
            return cards.ToArray();
        }
    }

    /// <summary>测试专用发牌器：首轮使用精确手牌/牌堆，后续轮次回退正常洗牌。</summary>
    internal sealed class FixedBattleDealer : BattleDealer
    {
        private readonly CardKind[] _playerHand;
        private readonly CardKind[] _playerDraw;
        private readonly CardKind[] _enemyHand;
        private readonly CardKind[] _enemyDraw;
        private bool _dealtPlayer;
        private bool _dealtEnemy;

        public FixedBattleDealer(
            BattleConfig config,
            CardKind[] playerHand,
            CardKind[] playerDraw,
            CardKind[] enemyHand,
            CardKind[] enemyDraw)
            : base(config)
        {
            _playerHand = playerHand;
            _playerDraw = playerDraw;
            _enemyHand = enemyHand;
            _enemyDraw = enemyDraw;
        }

        internal override void Deal(
            BattleSideState state,
            IReadOnlyList<CardKind> template,
            BattleRng rng)
        {
            if (state.Side == BattleSide.Player && !_dealtPlayer)
            {
                Fill(state, _playerHand, _playerDraw);
                _dealtPlayer = true;
                return;
            }
            if (state.Side == BattleSide.Enemy && !_dealtEnemy)
            {
                Fill(state, _enemyHand, _enemyDraw);
                _dealtEnemy = true;
                return;
            }

            base.Deal(state, template, rng);
        }

        private static void Fill(BattleSideState state, CardKind[] hand, CardKind[] draw)
        {
            state.HandList.AddRange(hand);
            state.DrawPileList.AddRange(draw);
        }
    }
}
