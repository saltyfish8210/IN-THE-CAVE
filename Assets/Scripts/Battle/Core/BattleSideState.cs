using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace InTheCave.Battle.Core
{
    /// <summary>单方战斗状态：手牌 3 张、本局未用 2 张、锁定的出牌顺序。</summary>
    public sealed class BattleSideState
    {
        internal readonly List<CardKind> HandList = new List<CardKind>();
        internal readonly List<CardKind> UnusedList = new List<CardKind>();
        internal int[] OrderIndices;
        internal bool OrderLocked;

        private readonly ReadOnlyCollection<CardKind> _handView;
        private readonly ReadOnlyCollection<CardKind> _unusedView;

        internal BattleSideState(BattleSide side)
        {
            Side = side;
            _handView = HandList.AsReadOnly();
            _unusedView = UnusedList.AsReadOnly();
        }

        public BattleSide Side { get; }
        public int Hope { get; internal set; }
        public int Faith { get; internal set; }

        public IReadOnlyList<CardKind> Hand { get { return _handView; } }
        public IReadOnlyList<CardKind> Unused { get { return _unusedView; } }
        public int HandCount { get { return HandList.Count; } }
        public int UnusedCount { get { return UnusedList.Count; } }
        public bool HasLockedOrder { get { return OrderLocked; } }

        internal CardKind CardForPair(int pairIndex)
        {
            return HandList[OrderIndices[pairIndex]];
        }

        internal void SetOrder(int[] order)
        {
            OrderIndices = order;
            OrderLocked = true;
        }

        internal void ResetForRound()
        {
            HandList.Clear();
            UnusedList.Clear();
            OrderIndices = null;
            OrderLocked = false;
        }
    }
}
