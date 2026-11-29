using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// UI 的顺序草稿：Order[slot] = hand index。点击交换只改这个草稿，
    /// 提交时转为排列；纯 C#，可在 EditMode 测试。
    /// </summary>
    public sealed class CardOrderDraft
    {
        private readonly List<CardKind> _hand;
        private readonly ReadOnlyCollection<CardKind> _handView;
        private readonly int[] _order;
        private readonly ReadOnlyCollection<int> _orderView;

        public CardOrderDraft(IReadOnlyList<CardKind> hand)
        {
            if (hand == null) throw new ArgumentNullException(nameof(hand));

            _hand = new List<CardKind>(hand);
            _handView = _hand.AsReadOnly();
            _order = new int[_hand.Count];
            for (int i = 0; i < _order.Length; i++)
            {
                _order[i] = i;
            }
            _orderView = Array.AsReadOnly(_order);
        }

        public IReadOnlyList<CardKind> Hand { get { return _handView; } }
        public IReadOnlyList<int> Order { get { return _orderView; } }
        public int Count { get { return _hand.Count; } }

        public CardKind CardAtSlot(int slot)
        {
            return _hand[_order[slot]];
        }

        public void Swap(int slotA, int slotB)
        {
            if (slotA < 0 || slotA >= _order.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(slotA));
            }
            if (slotB < 0 || slotB >= _order.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(slotB));
            }
            if (slotA == slotB) return;

            int tmp = _order[slotA];
            _order[slotA] = _order[slotB];
            _order[slotB] = tmp;
        }

        public void Reset()
        {
            for (int i = 0; i < _order.Length; i++)
            {
                _order[i] = i;
            }
        }

        public int[] ToArray()
        {
            return (int[])_order.Clone();
        }

        public bool IsValid()
        {
            return BattleOrder.IsValid(_order, _hand.Count);
        }
    }
}
