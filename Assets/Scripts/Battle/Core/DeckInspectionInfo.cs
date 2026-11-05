using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>牌库查看界面所需的数据快照。</summary>
    public sealed class DeckInspectionInfo
    {
        public CardCatalog Cards;
        public string EnemyName;
        public IReadOnlyList<CardKind> PlayerDeck;
        public IReadOnlyList<CardKind> EnemyDeck;
        public IReadOnlyList<CardKind> PlayerPlayed;
        public IReadOnlyList<CardKind> EnemyPlayed;
        public IReadOnlyList<CardKind> PlayerDiscards;
        public IReadOnlyList<CardKind> EnemyDiscards;
        public int PlayerHandCount;
        public int EnemyHandCount;
        public int PlayerDrawCount;
        public int EnemyDrawCount;
    }
}
