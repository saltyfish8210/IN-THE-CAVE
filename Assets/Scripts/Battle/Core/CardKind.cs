namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 纸牌身份。数值已序列化，不能重排/删除；Cave 复用了原 Darkness 的值 5。
    /// </summary>
    public enum CardKind
    {
        Person = 0,
        Statue = 1,
        Corpse = 2,
        Fool = 3,
        Child = 4,
        Cave = 5,
        HeadlessBuddha = 6,
        Silence = 7,
        GiantBuddha = 8,
        Resolute = 9
    }
}
