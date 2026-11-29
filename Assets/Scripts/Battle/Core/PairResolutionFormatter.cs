using System.Collections.Generic;
using System.Text;

namespace InTheCave.Battle.Core
{
    /// <summary>把一对结算格式化为日志/界面可读文本。</summary>
    public static class PairResolutionFormatter
    {
        public static string Format(
            PairResolution resolution,
            CardCatalog cards,
            BattleConfig config,
            string enemyDisplayName,
            int roundNumber = 0)
        {
            CardCatalog catalog = cards ?? CardCatalog.Default;
            BattleConfig battleConfig = config ?? BattleConfig.Default;
            string enemy = string.IsNullOrEmpty(enemyDisplayName) ? "Enemy" : enemyDisplayName;

            string playerName = BattleText.KindName(resolution.PlayerCard, catalog);
            string enemyName = BattleText.KindName(resolution.EnemyCard, catalog);

            StringBuilder sb = new StringBuilder();
            if (roundNumber > 0)
            {
                sb.Append("ROUND ").Append(roundNumber).Append(" · ");
            }
            sb.Append("PAIR ").Append(resolution.PairNumber).Append(" — You ").Append(playerName);
            sb.Append(" vs ").Append(enemy).Append(" ").Append(enemyName);
            sb.Append(" — STR ").Append(resolution.PlayerStrength)
              .Append(" : ").Append(resolution.EnemyStrength);

            if (resolution.ForcedWinnerApplied)
            {
                sb.Append(" [effect override]");
            }
            if (resolution.ResultSwapped)
            {
                sb.Append(" [CAVE swap]");
            }

            sb.Append(" — ");

            switch (resolution.Outcome)
            {
                case PairOutcome.PlayerWin:
                    sb.Append("You win. ").Append(enemy).Append(" loses ")
                      .Append(LossText(
                          resolution.EnemyFaithLoss,
                          resolution.EnemyHopeBefore,
                          resolution.EnemyHopeAfter));
                    sb.Append('.');
                    break;
                case PairOutcome.EnemyWin:
                    sb.Append(enemy).Append(" wins. You lose ")
                      .Append(LossText(
                          resolution.PlayerFaithLoss,
                          resolution.PlayerHopeBefore,
                          resolution.PlayerHopeAfter));
                    sb.Append('.');
                    break;
                default:
                    if (resolution.PlayerFaithLoss == resolution.EnemyFaithLoss)
                    {
                        sb.Append("Tie. Both lose ").Append(resolution.PlayerFaithLoss).Append(" FAITH");
                    }
                    else
                    {
                        sb.Append("Tie. You lose ").Append(resolution.PlayerFaithLoss)
                          .Append(" FAITH, ").Append(enemy).Append(" loses ")
                          .Append(resolution.EnemyFaithLoss).Append(" FAITH");
                    }
                    sb.Append('.');
                    break;
            }

            sb.Append("  | You H").Append(resolution.PlayerHopeAfter)
              .Append("/").Append(battleConfig.MaxHope)
              .Append(" F").Append(resolution.PlayerFaithAfter)
              .Append("/").Append(battleConfig.MaxFaith)
              .Append("  ").Append(enemy)
              .Append(" H").Append(resolution.EnemyHopeAfter)
              .Append("/").Append(battleConfig.MaxHope)
              .Append(" F").Append(resolution.EnemyFaithAfter)
              .Append("/").Append(battleConfig.MaxFaith);

            return sb.ToString();
        }

        private static string LossText(int faithLoss, int hopeBefore, int hopeAfter)
        {
            int hopeLoss = hopeBefore - hopeAfter;
            if (faithLoss == 0 && hopeLoss > 0)
            {
                return hopeLoss + " HOPE";
            }
            return faithLoss + " FAITH";
        }
    }
}
