namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 纸牌身份。新增牌型只需在此加值，并在 CardCatalog / CardEffectCatalog /
    /// BattleRuleCatalog / CardVisualCatalog 注册。
    /// Statue 指石窟中的佛像/雕像（原设计文档里的“像”），不是图片。
    /// </summary>
    public enum CardKind
    {
        Person = 0,
        Statue = 1,
        Corpse = 2,
        Fool = 3,
        Child = 4,
        Darkness = 5,
        HeadlessBuddha = 6,
        Silence = 7,
        GiantBuddha = 8,
        Resolute = 9
    }
}
