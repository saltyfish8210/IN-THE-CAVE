using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace InTheCave.Battle.Core
{
    /// <summary>一个回合的最终出牌和按顺序产生的事件。</summary>
    public sealed class TurnOutcome
    {
        private readonly ReadOnlyCollection<BattleEvent> _events;

        public TurnOutcome(
            CardKind playerCard,
            CardKind enemyCard,
            IEnumerable<BattleEvent> events)
        {
            PlayerCard = playerCard;
            EnemyCard = enemyCard;
            _events = new List<BattleEvent>(events ?? new List<BattleEvent>()).AsReadOnly();
        }

        public CardKind PlayerCard { get; }
        public CardKind EnemyCard { get; }
        public IReadOnlyList<BattleEvent> Events { get { return _events; } }
    }
}
