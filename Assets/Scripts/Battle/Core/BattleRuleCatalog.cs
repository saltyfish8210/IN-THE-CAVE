using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 规则 ID -> 玩家可读描述。新增效果只需注册描述，
    /// formatter / DeepSeek prompt / 战斗交互面板不需要再改 switch。
    /// </summary>
    public sealed class BattleRuleCatalog
    {
        private readonly Dictionary<string, string> _descriptions;

        public static BattleRuleCatalog Default { get; } = new BattleRuleCatalog(new Dictionary<string, string>
        {
            { BattleRuleIds.PersonVsPersonBase, "MORTAL vs MORTAL — both sides lose 1 FAITH." },
            { BattleRuleIds.PersonVsStatueGain, "MORTAL vs STATUE — the MORTAL side gains 1 FAITH." },
            { BattleRuleIds.ChildVsStatueGain, "CHILD vs STATUE — the CHILD side gains 1 FAITH." },
            { BattleRuleIds.GiantBuddhaVsPersonFaithGain, "GIANT BUDDHA vs MORTAL — the MORTAL side gains 1 FAITH." },
            { BattleRuleIds.ChildVsCorpseHopeLoss, "CHILD vs CORPSE — the CHILD side loses 1 HOPE and the CORPSE side loses 1 FAITH." },
            { BattleRuleIds.PersonVsCorpseHopeLoss, "MORTAL vs CORPSE — the MORTAL side loses 1 HOPE." },
            { BattleRuleIds.CorpseSoloFaithLoss, "CORPSE — its owner loses 1 FAITH." },
            { BattleRuleIds.FoolSoloOpponentFaithGain, "FOOL — the opponent gains 1 FAITH." },
            { BattleRuleIds.DarknessSoloFaithLoss, "DARKNESS — its owner loses 1 FAITH and the opponent loses 2 FAITH." },
            { BattleRuleIds.HeadlessBuddhaVsPersonFaithLoss, "BUDDHA HEAD vs MORTAL — the MORTAL side loses 1 FAITH." },
            { BattleRuleIds.SilenceVsPersonGain, "PEACE vs MORTAL — the MORTAL side gains 2 FAITH." },
            { BattleRuleIds.SilenceVsCorpseGain, "PEACE vs CORPSE — the CORPSE side gains 2 FAITH." },
            { BattleRuleIds.GiantBuddhaSoloFaithGain, "GIANT BUDDHA — its owner gains 1 FAITH." },
            { BattleRuleIds.ResoluteVsStatueFaithLoss, "RESOLUTE vs STATUE — the STATUE side loses 1 FAITH." },
            { BattleRuleIds.ResoluteVsGiantBuddhaFaithLoss, "RESOLUTE vs GIANT BUDDHA — the GIANT BUDDHA side loses 2 FAITH." }
        });

        public BattleRuleCatalog(IReadOnlyDictionary<string, string> descriptions)
        {
            _descriptions = new Dictionary<string, string>(descriptions);
        }

        public IReadOnlyDictionary<string, string> All { get { return _descriptions; } }

        public bool TryGetDescription(string ruleId, out string description)
        {
            if (string.IsNullOrEmpty(ruleId))
            {
                description = null;
                return false;
            }
            return _descriptions.TryGetValue(ruleId, out description);
        }

        public string GetDescription(string ruleId)
        {
            string description;
            return TryGetDescription(ruleId, out description) ? description : ruleId;
        }
    }
}
