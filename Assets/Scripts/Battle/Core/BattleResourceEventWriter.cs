using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>资源变化日志的唯一生成点；新规则没有 overflow。</summary>
    internal static class BattleResourceEventWriter
    {
        public static void Append(
            List<BattleEvent> events,
            BattleSide side,
            BattleSideState state,
            ResourceChange change,
            int hopeBefore,
            int faithBefore,
            BattleConfig config,
            string enemyDisplayName,
            int roundNumber,
            int pairNumber)
        {
            events.Add(new BattleEvent(
                BattleEventType.ResourceChanged,
                BattleEventVisibility.Public,
                roundNumber,
                pairNumber,
                side,
                hopeDelta: state.Hope - hopeBefore,
                faithDelta: state.Faith - faithBefore,
                message: BattleText.SideName(side, enemyDisplayName)
                         + ": HOPE " + state.Hope + "/" + config.MaxHope
                         + " / FAITH " + state.Faith + "/" + config.MaxFaith));

            if (change.FaithDepleted)
            {
                string message = change.FaithDepletionPaid
                    ? BattleText.PossessiveName(side, enemyDisplayName)
                      + " FAITH hit 0 — loses 1 HOPE and refills FAITH."
                    : BattleText.PossessiveName(side, enemyDisplayName)
                      + " FAITH hit 0 with no HOPE left — HOPE and FAITH are both 0.";

                events.Add(new BattleEvent(
                    BattleEventType.FaithDepleted,
                    BattleEventVisibility.Public,
                    roundNumber,
                    pairNumber,
                    side,
                    message: message));
            }
        }
    }
}
