using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace InTheCave.Battle.Core
{
    /// <summary>某个敌人的牌组定义（v1 由 BattleContent 内置）。</summary>
    public sealed class BattleEnemyDefinition
    {
        private readonly ReadOnlyCollection<CardKind> _deck;
        private readonly ReadOnlyCollection<CardKind> _playerDeck;

        public BattleEnemyDefinition(
            string id,
            string displayName,
            IEnumerable<CardKind> deck,
            IEnumerable<CardKind> playerDeck = null,
            BattleEnemyAiProfile aiProfile = null)
        {
            if (deck == null) throw new ArgumentNullException(nameof(deck));
            Id = id ?? string.Empty;
            DisplayName = string.IsNullOrEmpty(displayName) ? Id : displayName;
            _deck = new List<CardKind>(deck).AsReadOnly();
            _playerDeck = playerDeck == null
                ? null
                : new List<CardKind>(playerDeck).AsReadOnly();
            AiProfile = aiProfile ?? BattleEnemyAiProfileDefaults.For(Id);
        }

        public string Id { get; private set; }
        public string DisplayName { get; private set; }
        public IReadOnlyList<CardKind> Deck { get { return _deck; } }
        public BattleEnemyAiProfile AiProfile { get; private set; }

        /// <summary>可选：与该敌人战斗时玩家使用的特殊牌组；为空则用默认玩家牌组。</summary>
        public IReadOnlyList<CardKind> PlayerDeck { get { return _playerDeck; } }

        public bool HasPlayerDeck
        {
            get { return _playerDeck != null && _playerDeck.Count > 0; }
        }
    }
}
