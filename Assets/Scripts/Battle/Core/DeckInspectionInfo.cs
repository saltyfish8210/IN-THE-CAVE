using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>牌库查看界面所需的数据快照（双方手牌公开）。</summary>
    public sealed class DeckInspectionInfo
    {
        public CardCatalog Cards;
        public BattleConfig Config;
        public string EnemyName;
        public int RoundNumber;
        public IReadOnlyList<CardKind> PlayerDeck;
        public IReadOnlyList<CardKind> EnemyDeck;
        public IReadOnlyList<CardKind> PlayerHand;
        public IReadOnlyList<CardKind> EnemyHand;
        public IReadOnlyList<CardKind> PlayerUnused;
        public IReadOnlyList<CardKind> EnemyUnused;
        public IReadOnlyList<PairResolution> Pairs;
    }
}
