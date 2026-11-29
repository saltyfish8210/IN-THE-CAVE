using System;
using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 发牌器：整副洗牌 → 发 HandSize 张 → 剩余进 Unused（本局不会再抽）。
    /// internal virtual 给测试提供确定性发牌 seam。
    /// </summary>
    internal class BattleDealer
    {
        private readonly BattleConfig _config;

        internal BattleDealer(BattleConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        internal virtual void Deal(
            BattleSideState state,
            IReadOnlyList<CardKind> template,
            BattleRng rng)
        {
            List<CardKind> pile = new List<CardKind>(template);
            rng.Shuffle(pile);

            int handSize = Math.Min(_config.HandSize, pile.Count);
            for (int i = 0; i < handSize; i++)
            {
                state.HandList.Add(pile[i]);
            }
            for (int i = handSize; i < pile.Count; i++)
            {
                state.UnusedList.Add(pile[i]);
            }
        }
    }
}
