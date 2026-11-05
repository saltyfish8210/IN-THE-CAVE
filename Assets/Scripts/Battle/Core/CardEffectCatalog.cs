using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 三类效果规则的注册表。规则顺序就是结算/日志顺序。
    /// 可注入自定义 catalog 用于测试或未来的数据加载器。
    /// </summary>
    public sealed class CardEffectCatalog
    {
        public static CardEffectCatalog Default { get; } = new CardEffectCatalog(
            new ICardSelfEffectRule[]
            {
                new CorpseSelfFaithLossRule(),
                new FoolOpponentFaithGainRule(),
                new DarknessSelfFaithLossRule(),
                new GiantBuddhaSelfFaithGainRule()
            },
            new ICardPlayEffectRule[0],
            new IMatchupRule[]
            {
                new PersonVsPersonRule(),
                new PersonVsStatueRule(),
                new PersonVsCorpseRule(),
                new ChildVsStatueRule(),
                new ChildVsCorpseRule(),
                new GiantBuddhaVsPersonRule(),
                new ResoluteVsStatueRule(),
                new ResoluteVsGiantBuddhaRule(),
                new HeadlessBuddhaVsPersonRule(),
                new SilenceVsPersonRule(),
                new SilenceVsCorpseRule()
            });

        private readonly ReadOnlyCollection<ICardSelfEffectRule> _selfEffectRules;
        private readonly ReadOnlyCollection<ICardPlayEffectRule> _playEffectRules;
        private readonly ReadOnlyCollection<IMatchupRule> _matchupRules;

        public CardEffectCatalog(
            IEnumerable<ICardSelfEffectRule> selfEffectRules,
            IEnumerable<ICardPlayEffectRule> playEffectRules,
            IEnumerable<IMatchupRule> matchupRules)
        {
            _selfEffectRules = Copy(selfEffectRules, nameof(selfEffectRules));
            _playEffectRules = Copy(playEffectRules, nameof(playEffectRules));
            _matchupRules = Copy(matchupRules, nameof(matchupRules));
        }

        public IReadOnlyList<ICardSelfEffectRule> SelfEffectRules { get { return _selfEffectRules; } }
        public IReadOnlyList<ICardPlayEffectRule> PlayEffectRules { get { return _playEffectRules; } }
        public IReadOnlyList<IMatchupRule> MatchupRules { get { return _matchupRules; } }

        private static ReadOnlyCollection<T> Copy<T>(IEnumerable<T> items, string name)
        {
            if (items == null) throw new ArgumentNullException(name);

            List<T> list = new List<T>();
            foreach (T item in items)
            {
                if (item == null) throw new ArgumentException("Rule cannot be null.", name);
                list.Add(item);
            }
            return list.AsReadOnly();
        }
    }
}
