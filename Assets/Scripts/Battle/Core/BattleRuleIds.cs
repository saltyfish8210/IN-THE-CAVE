namespace InTheCave.Battle.Core
{
    /// <summary>规则 ID 常量。效果和文案目录共用，避免字符串漂移。</summary>
    public static class BattleRuleIds
    {
        public const string PersonVsPersonBase = "PersonVsPersonBase";
        public const string PersonVsStatueGain = "PersonVsStatueGain";
        public const string ChildVsStatueGain = "ChildVsStatueGain";
        public const string ChildVsCorpseHopeLoss = "ChildVsCorpseHopeLoss";
        public const string PersonVsCorpseHopeLoss = "PersonVsCorpseHopeLoss";
        public const string CorpseSoloFaithLoss = "CorpseSoloFaithLoss";
        public const string FoolSoloOpponentFaithGain = "FoolSoloOpponentFaithGain";
        public const string DarknessSoloFaithLoss = "DarknessSoloFaithLoss";
        public const string HeadlessBuddhaVsPersonFaithLoss = "HeadlessBuddhaVsPersonFaithLoss";
        public const string SilenceVsPersonGain = "SilenceVsPersonGain";
        public const string SilenceVsCorpseGain = "SilenceVsCorpseGain";
        public const string GiantBuddhaSoloFaithGain = "GiantBuddhaSoloFaithGain";
        public const string GiantBuddhaVsPersonFaithGain = "GiantBuddhaVsPersonFaithGain";
        public const string ResoluteVsStatueFaithLoss = "ResoluteVsStatueFaithLoss";
        public const string ResoluteVsGiantBuddhaFaithLoss = "ResoluteVsGiantBuddhaFaithLoss";
    }
}
