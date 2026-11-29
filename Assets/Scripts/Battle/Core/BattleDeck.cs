using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace InTheCave.Battle.Core
{
    /// <summary>不可变的牌组描述，用于校验和计数。</summary>
    public sealed class BattleDeck
    {
        private readonly ReadOnlyCollection<CardKind> _cards;

        public BattleDeck(IEnumerable<CardKind> cards)
        {
            if (cards == null) throw new ArgumentNullException(nameof(cards));
            _cards = new List<CardKind>(cards).AsReadOnly();
        }

        public int Count { get { return _cards.Count; } }

        public int CountOf(CardKind kind)
        {
            int count = 0;
            for (int i = 0; i < _cards.Count; i++)
            {
                if (_cards[i] == kind) count++;
            }
            return count;
        }

        public bool IsValid(int expectedCount = 5)
        {
            return Count == expectedCount;
        }

        public void Validate(int expectedCount = 5)
        {
            if (Count != expectedCount)
            {
                throw new ArgumentException(
                    "Deck must contain exactly " + expectedCount + " cards, got " + Count + ".",
                    nameof(expectedCount));
            }
        }

        public CardKind[] ToArray()
        {
            return new List<CardKind>(_cards).ToArray();
        }
    }
}
