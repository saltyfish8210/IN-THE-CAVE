using System;
using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 发牌器。internal virtual 是为了给测试提供确定性发牌 seam；
    /// 生产逻辑保持“先洗牌、再发手牌、剩余进牌堆”。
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
                state.DrawPileList.Add(pile[i]);
            }
        }
    }
}
