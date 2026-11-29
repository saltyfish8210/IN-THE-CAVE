using System;
using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 10 种牌的唯一默认定义表。CardCatalog.Default、SO 迁移和运行时兜底都从这里取。
    /// </summary>
    public static class CardDefinitionDefaults
    {
        private static readonly Dictionary<CardKind, CardDefinition> Definitions = Build();

        public static CardDefinition For(CardKind kind)
        {
            CardDefinition definition;
            if (!Definitions.TryGetValue(kind, out definition))
            {
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "No default card definition.");
            }
            return definition;
        }

        public static IReadOnlyList<CardDefinition> CreateAll()
        {
            List<CardDefinition> all = new List<CardDefinition>(Definitions.Values);
            all.Sort((a, b) => ((int)a.Kind).CompareTo((int)b.Kind));
            return all;
        }

        public static string DefaultDisplayName(CardKind kind)
        {
            return For(kind).DisplayName;
        }

        private static Dictionary<CardKind, CardDefinition> Build()
        {
            Dictionary<CardKind, CardDefinition> result =
                new Dictionary<CardKind, CardDefinition>();

            Add(result, new CardDefinition(
                CardKind.Person, "MORTAL",
                CardStrengthSource.CurrentHope, 0,
                CardEffectKind.None, 0,
                false, false, "none"));

            Add(result, new CardDefinition(
                CardKind.Statue, "STATUE",
                CardStrengthSource.CurrentFaith, 0,
                CardEffectKind.None, 0,
                true, false, "none"));

            Add(result, new CardDefinition(
                CardKind.Corpse, "CORPSE",
                CardStrengthSource.Constant, 1,
                CardEffectKind.CorpseBeatsBuddhaClass, 1,
                false, false, "self FAITH-1 before strength; beats Buddha-class; a Buddha-class opponent loses 1 HOPE instead of 2 FAITH",
                0, 1));

            Add(result, new CardDefinition(
                CardKind.Fool, "FOOL",
                CardStrengthSource.Constant, 3,
                CardEffectKind.None, 0,
                false, false, "none"));

            Add(result, new CardDefinition(
                CardKind.Child, "CHILD",
                CardStrengthSource.CurrentHope, 0,
                CardEffectKind.ChildLosesToCorpse, 0,
                false, false, "loses to CORPSE regardless of strength", 1));

            Add(result, new CardDefinition(
                CardKind.Cave, "CAVE",
                CardStrengthSource.CurrentHope, 0,
                CardEffectKind.CaveSwapPairResult, 0,
                true, false, "swaps the winner and loser of this pair"));

            Add(result, new CardDefinition(
                CardKind.HeadlessBuddha, "BUDDHA HEAD",
                CardStrengthSource.CurrentFaith, 0,
                CardEffectKind.HeadlessBuddhaOpponentFaithLoss, 1,
                true, false, "the opponent loses 1 FAITH"));

            Add(result, new CardDefinition(
                CardKind.Silence, "PEACE",
                CardStrengthSource.Constant, 1,
                CardEffectKind.PeaceReduceBaseFaithLoss, 1,
                false, false, "both sides' base FAITH loss is reduced by 1 this pair; CORPSE self-loss still applies"));

            Add(result, new CardDefinition(
                CardKind.GiantBuddha, "GIANT BUDDHA",
                CardStrengthSource.CurrentFaith, 0,
                CardEffectKind.GiantBuddhaFaithBeforeStrength, 2,
                true, false, "owner gains 2 FAITH before strength is calculated"));

            Add(result, new CardDefinition(
                CardKind.Resolute, "RESOLUTE",
                CardStrengthSource.Constant, 2,
                CardEffectKind.Resolute, 1,
                false, false, "strength 2, +1 for each previous play this battle; when it loses or ties, its FAITH loss is reduced by 1",
                0, 1));

            return result;
        }

        private static void Add(Dictionary<CardKind, CardDefinition> target, CardDefinition definition)
        {
            target.Add(definition.Kind, definition);
        }
    }
}
