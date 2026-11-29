namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 当前规则表里的具体效果实现。
    /// 所有效果都在 OnBeforeStrength 中完成登记；依赖胜负的后果由上下文记录，
    /// 在结果确定后由 PairResolutionRules 统一应用。
    /// </summary>
    public sealed class NoOpCardEffect : ICardPairEffect
    {
        public CardEffectKind Kind { get { return CardEffectKind.None; } }
        public void OnBeforeStrength(CardPairContext context, BattleSide owner) { }
    }

    /// <summary>尸体：强度前自损 1 FAITH、对佛像类强制获胜；佛像类对手失败时 HOPE-1 代替 FAITH-2。</summary>
    public sealed class CorpseBeatsBuddhaEffect : ICardPairEffect
    {
        public CardEffectKind Kind { get { return CardEffectKind.CorpseBeatsBuddhaClass; } }

        public void OnBeforeStrength(CardPairContext context, BattleSide owner)
        {
            CardDefinition definition = context.Definition(owner);
            int selfLoss = definition.EffectMagnitude;
            if (selfLoss > 0)
            {
                context.AddFaithDelta(owner, -selfLoss);
            }

            BattleSide opponent = Opponent(owner);
            if (context.IsBuddhaClass(opponent))
            {
                context.ForceWinner(owner);
                int hopeLoss = definition.EffectMagnitude2;
                if (hopeLoss > 0)
                {
                    context.ReplaceDefeatFaithLossWithHope(opponent, hopeLoss);
                }
            }
        }

        private static BattleSide Opponent(BattleSide owner)
        {
            return owner == BattleSide.Player ? BattleSide.Enemy : BattleSide.Player;
        }
    }

    /// <summary>孩子：面对“尸体”时无视强度失败（由尸体一方获胜）。</summary>
    public sealed class ChildLosesToCorpseEffect : ICardPairEffect
    {
        public CardEffectKind Kind { get { return CardEffectKind.ChildLosesToCorpse; } }

        public void OnBeforeStrength(CardPairContext context, BattleSide owner)
        {
            BattleSide opponent = owner == BattleSide.Player ? BattleSide.Enemy : BattleSide.Player;
            if (context.Card(opponent) == CardKind.Corpse)
            {
                context.ForceWinner(opponent);
            }
        }
    }

    /// <summary>迷窟：强度前登记交换，比较后交换本对的胜负结果（平局不变）。</summary>
    public sealed class CaveSwapPairResultEffect : ICardPairEffect
    {
        public CardEffectKind Kind { get { return CardEffectKind.CaveSwapPairResult; } }

        public void OnBeforeStrength(CardPairContext context, BattleSide owner)
        {
            context.RequestResultSwap();
        }
    }

    /// <summary>佛首：强度前让对手 FAITH-1（因此会影响对手本对的 FAITH 强度）。</summary>
    public sealed class HeadlessBuddhaOpponentFaithLossEffect : ICardPairEffect
    {
        public CardEffectKind Kind { get { return CardEffectKind.HeadlessBuddhaOpponentFaithLoss; } }

        public void OnBeforeStrength(CardPairContext context, BattleSide owner)
        {
            int drain = context.Definition(owner).EffectMagnitude;
            if (drain <= 0) return;

            BattleSide opponent = owner == BattleSide.Player ? BattleSide.Enemy : BattleSide.Player;
            context.AddFaithDelta(opponent, -drain);
        }
    }

    /// <summary>安宁：强度前登记；本对双方的基础 FAITH 损失各 -1（尸体自损等仍生效）。</summary>
    public sealed class PeaceReduceBaseFaithLossEffect : ICardPairEffect
    {
        public CardEffectKind Kind { get { return CardEffectKind.PeaceReduceBaseFaithLoss; } }

        public void OnBeforeStrength(CardPairContext context, BattleSide owner)
        {
            int reduction = context.Definition(owner).EffectMagnitude;
            if (reduction <= 0) return;

            context.ReduceFaithLoss(BattleSide.Player, reduction);
            context.ReduceFaithLoss(BattleSide.Enemy, reduction);
        }
    }

    /// <summary>巨佛：在计算强度前给自己 +2 FAITH（最终受 5 上限约束）。</summary>
    public sealed class GiantBuddhaFaithBeforeStrengthEffect : ICardPairEffect
    {
        public CardEffectKind Kind { get { return CardEffectKind.GiantBuddhaFaithBeforeStrength; } }

        public void OnBeforeStrength(CardPairContext context, BattleSide owner)
        {
            int gain = context.Definition(owner).EffectMagnitude;
            if (gain > 0)
            {
                context.AddFaithDelta(owner, gain);
            }
        }
    }

    /// <summary>
    /// 坚定：强度 = 2 + 本场此前打出次数；强度前登记失败/平局时 FAITH 损失 -1。
    /// </summary>
    public sealed class ResoluteEffect : ICardPairEffect
    {
        public CardEffectKind Kind { get { return CardEffectKind.Resolute; } }

        public void OnBeforeStrength(CardPairContext context, BattleSide owner)
        {
            CardDefinition definition = context.Definition(owner);
            int growth = definition.EffectMagnitude;
            if (growth > 0)
            {
                context.AddStrengthBonus(owner, growth * context.ResolutePlays(owner));
            }

            int reduction = definition.EffectMagnitude2;
            if (reduction > 0)
            {
                context.ReduceFaithLoss(owner, reduction);
            }
        }
    }
}
