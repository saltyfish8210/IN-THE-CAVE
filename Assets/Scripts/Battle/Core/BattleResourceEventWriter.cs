using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 资源变化日志的唯一生成点。回合结算与每局结束 FAITH-1 共用，
    /// 保证“上限显示 / 敌人名字 / 耗尽 / 溢出”文案只有一份实现。
    /// </summary>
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
            int turnNumber)
        {
            events.Add(new BattleEvent(
                BattleEventType.ResourceChanged,
                BattleEventVisibility.Public,
                roundNumber,
                turnNumber,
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
                    turnNumber,
                    side,
                    message: message));
            }

            if (change.FaithOverflowed)
            {
                events.Add(new BattleEvent(
                    BattleEventType.FaithOverflowed,
                    BattleEventVisibility.Public,
                    roundNumber,
                    turnNumber,
                    side,
                    message: BattleText.PossessiveName(side, enemyDisplayName)
                             + " FAITH overflowed — gains 1 HOPE; FAITH rolls over from 0."));
            }
        }
    }
}
