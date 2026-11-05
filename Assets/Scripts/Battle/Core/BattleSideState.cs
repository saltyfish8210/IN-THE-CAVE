using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 单方战斗状态。内部集合只允许 Core 修改；
    /// 对外暴露 ReadOnlyCollection，调用方不能强转回 List 修改。
    /// </summary>
    public sealed class BattleSideState
    {
        internal readonly List<CardKind> HandList = new List<CardKind>();
        internal readonly List<CardKind> DrawPileList = new List<CardKind>();
        internal readonly List<CardKind> PlayedList = new List<CardKind>();
        internal readonly List<CardKind> DiscardList = new List<CardKind>();

        private readonly ReadOnlyCollection<CardKind> _handView;
        private readonly ReadOnlyCollection<CardKind> _drawPileView;
        private readonly ReadOnlyCollection<CardKind> _playedView;
        private readonly ReadOnlyCollection<CardKind> _discardView;

        internal BattleSideState(BattleSide side)
        {
            Side = side;
            _handView = HandList.AsReadOnly();
            _drawPileView = DrawPileList.AsReadOnly();
            _playedView = PlayedList.AsReadOnly();
            _discardView = DiscardList.AsReadOnly();
        }

        public BattleSide Side { get; }
        public int Hope { get; internal set; }
        public int Faith { get; internal set; }
        public CardKind? PendingCard { get; internal set; }

        public IReadOnlyList<CardKind> Hand { get { return _handView; } }
        public IReadOnlyList<CardKind> DrawPile { get { return _drawPileView; } }
        public IReadOnlyList<CardKind> Played { get { return _playedView; } }
        public IReadOnlyList<CardKind> Discard { get { return _discardView; } }

        public int HandCount { get { return HandList.Count; } }
        public int DrawPileCount { get { return DrawPileList.Count; } }

        internal void ResetForRound()
        {
            HandList.Clear();
            DrawPileList.Clear();
            PlayedList.Clear();
            DiscardList.Clear();
            PendingCard = null;
        }
    }
}
