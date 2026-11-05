using System;
using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 效果规则的受控上下文：规则只能排队资源增量、（预留）替换出牌、读取公开信息，
    /// 不能直接拿到可变集合。新增效果不需要扩展引擎状态访问。
    /// </summary>
    public sealed class BattleEffectContext
    {
        private readonly BattleSideState _player;
        private readonly BattleSideState _enemy;
        private readonly BattleRng _playerRng;
        private readonly BattleRng _enemyRng;
        private readonly List<RuleApplication> _applications = new List<RuleApplication>();
        private readonly List<CardInteraction> _interactions = new List<CardInteraction>();

        internal BattleEffectContext(
            CardKind playerCard,
            CardKind enemyCard,
            int roundNumber,
            int turnNumber,
            BattleSideState player,
            BattleSideState enemy,
            BattleRng playerRng,
            BattleRng enemyRng)
        {
            PlayerCard = playerCard;
            EnemyCard = enemyCard;
            RoundNumber = roundNumber;
            TurnNumber = turnNumber;
            _player = player ?? throw new ArgumentNullException(nameof(player));
            _enemy = enemy ?? throw new ArgumentNullException(nameof(enemy));
            _playerRng = playerRng ?? throw new ArgumentNullException(nameof(playerRng));
            _enemyRng = enemyRng ?? throw new ArgumentNullException(nameof(enemyRng));
        }

        public CardKind PlayerCard { get; private set; }
        public CardKind EnemyCard { get; private set; }
        public int RoundNumber { get; }
        public int TurnNumber { get; }

        internal IReadOnlyList<RuleApplication> Applications { get { return _applications; } }
        internal IReadOnlyList<CardInteraction> Interactions { get { return _interactions; } }

        public void AddHopeDelta(BattleSide side, int delta, string ruleId)
        {
            _applications.Add(new RuleApplication(ruleId, side, delta, 0));
        }

        public void AddFaithDelta(BattleSide side, int delta, string ruleId)
        {
            _applications.Add(new RuleApplication(ruleId, side, 0, delta));
        }

        public int Hope(BattleSide side)
        {
            return State(side).Hope;
        }

        public int Faith(BattleSide side)
        {
            return State(side).Faith;
        }

        public int HandCount(BattleSide side)
        {
            return State(side).HandCount;
        }

        public int DrawPileCount(BattleSide side)
        {
            return State(side).DrawPileCount;
        }

        public IReadOnlyList<CardKind> PublicDiscards(BattleSide side)
        {
            return State(side).Discard;
        }

        /// <summary>
        /// 预留扩展点：把 target 本回合的牌弃掉，从其剩余牌堆随机抽一张替换。
        /// 当前规则表未使用；牌堆为空时不做替换，返回 false。
        /// </summary>
        public bool ReplacePlayedCard(BattleSide target, string ruleId, string displayName)
        {
            BattleSideState state = State(target);
            CardKind discarded = CurrentCard(target);

            if (state.DrawPileList.Count == 0)
            {
                _interactions.Add(new CardInteraction(
                    target,
                    discarded,
                    null,
                    ruleId,
                    displayName,
                    displayName + " — " + Subject(target) + " " +
                    (target == BattleSide.Player ? "have" : "has") + " no cards left to draw."));
                return false;
            }

            BattleRng rng = target == BattleSide.Player ? _playerRng : _enemyRng;
            int drawIndex = rng.NextInt(state.DrawPileList.Count);
            CardKind drawn = state.DrawPileList[drawIndex];
            state.DrawPileList.RemoveAt(drawIndex);
            state.DiscardList.Add(discarded);
            state.PendingCard = drawn;

            if (target == BattleSide.Player)
            {
                PlayerCard = drawn;
            }
            else
            {
                EnemyCard = drawn;
            }

            _interactions.Add(new CardInteraction(
                target,
                discarded,
                drawn,
                ruleId,
                displayName,
                displayName + " — " + Subject(target) + " " +
                (target == BattleSide.Player ? "discard" : "discards") + " " +
                BattleText.KindName(discarded) + " and " +
                (target == BattleSide.Player ? "draw " : "draws ") +
                BattleText.KindName(drawn) + "."));

            return true;
        }

        internal void ClearApplications()
        {
            _applications.Clear();
        }

        internal void ClearInteractions()
        {
            _interactions.Clear();
        }

        private BattleSideState State(BattleSide side)
        {
            return side == BattleSide.Player ? _player : _enemy;
        }

        private CardKind CurrentCard(BattleSide side)
        {
            return side == BattleSide.Player ? PlayerCard : EnemyCard;
        }

        private static string Subject(BattleSide side)
        {
            return side == BattleSide.Player ? "You" : "Enemy";
        }
    }
}
