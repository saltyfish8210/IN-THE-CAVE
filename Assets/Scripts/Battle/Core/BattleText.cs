namespace InTheCave.Battle.Core
{
    /// <summary>
    /// Core 内统一的卡牌/阵营/结果文案。卡牌名来自 CardCatalog，
    /// 新增卡牌只需要注册 CardDefinition，不需要再改 switch。
    /// </summary>
    public static class BattleText
    {
        public static string KindName(CardKind kind)
        {
            return KindName(kind, null);
        }

        /// <summary>按指定目录取名；目录为空时回退到 Default。</summary>
        public static string KindName(CardKind kind, CardCatalog cards)
        {
            CardDefinition definition;
            CardCatalog catalog = cards ?? CardCatalog.Default;
            if (catalog.TryGet(kind, out definition))
            {
                return definition.DisplayName;
            }
            return kind.ToString().ToUpperInvariant();
        }

        public static string KindName(CardKind? kind)
        {
            return kind.HasValue ? KindName(kind.Value) : "???";
        }

        public static string KindName(CardKind? kind, CardCatalog cards)
        {
            return kind.HasValue ? KindName(kind.Value, cards) : "???";
        }

        public static string SideName(BattleSide side)
        {
            return side == BattleSide.Player ? "You" : "Enemy";
        }

        /// <summary>日志里用敌人的实际名字代替 "Enemy"；没有名字时回退。</summary>
        public static string SideName(BattleSide side, string enemyDisplayName)
        {
            if (side == BattleSide.Player)
            {
                return "You";
            }
            return string.IsNullOrEmpty(enemyDisplayName) ? "Enemy" : enemyDisplayName;
        }

        public static string PossessiveName(BattleSide side)
        {
            return side == BattleSide.Player ? "Your" : "Enemy's";
        }

        public static string PossessiveName(BattleSide side, string enemyDisplayName)
        {
            if (side == BattleSide.Player)
            {
                return "Your";
            }
            return string.IsNullOrEmpty(enemyDisplayName) ? "Enemy's" : enemyDisplayName + "'s";
        }

        public static string OutcomeText(BattleOutcome outcome)
        {
            switch (outcome)
            {
                case BattleOutcome.PlayerWin: return "YOU WIN";
                case BattleOutcome.EnemyWin: return "YOU LOSE";
                case BattleOutcome.Draw: return "DRAW";
                default: return "NO RESULT";
            }
        }
    }
}
