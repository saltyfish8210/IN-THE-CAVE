using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 卡牌元数据目录。新增卡牌在这里注册；引擎/管线不感知具体牌种。
    /// 可注入自定义目录用于测试或未来的数据加载器。
    /// </summary>
    public sealed class CardCatalog
    {
        private readonly Dictionary<CardKind, CardDefinition> _byKind;
        private readonly ReadOnlyCollection<CardDefinition> _all;

        public static CardCatalog Default { get; } = CreateDefault();

        public CardCatalog(IEnumerable<CardDefinition> definitions)
        {
            if (definitions == null) throw new ArgumentNullException(nameof(definitions));

            List<CardDefinition> all = new List<CardDefinition>();
            Dictionary<CardKind, CardDefinition> byKind = new Dictionary<CardKind, CardDefinition>();

            foreach (CardDefinition definition in definitions)
            {
                if (definition == null)
                {
                    throw new ArgumentException("Card definition cannot be null.", nameof(definitions));
                }
                if (byKind.ContainsKey(definition.Kind))
                {
                    throw new ArgumentException("Duplicate card kind: " + definition.Kind, nameof(definitions));
                }

                byKind.Add(definition.Kind, definition);
                all.Add(definition);
            }

            _byKind = byKind;
            _all = all.AsReadOnly();
        }

        public IReadOnlyList<CardDefinition> All { get { return _all; } }

        public CardDefinition Get(CardKind kind)
        {
            CardDefinition definition;
            if (!_byKind.TryGetValue(kind, out definition))
            {
                throw new InvalidOperationException("Card kind is not registered: " + kind);
            }
            return definition;
        }

        public bool TryGet(CardKind kind, out CardDefinition definition)
        {
            return _byKind.TryGetValue(kind, out definition);
        }

        private static CardCatalog CreateDefault()
        {
            return new CardCatalog(new[]
            {
                new CardDefinition(CardKind.Person, "MORTAL", new CardAiProfile(CardAiRole.Aggressive)),
                new CardDefinition(CardKind.Statue, "STATUE", new CardAiProfile(CardAiRole.Safe)),
                new CardDefinition(CardKind.Corpse, "CORPSE", new CardAiProfile(CardAiRole.CounterPerson)),
                new CardDefinition(CardKind.Fool, "FOOL", new CardAiProfile(CardAiRole.Bad)),
                new CardDefinition(CardKind.Child, "CHILD", new CardAiProfile(CardAiRole.Disruptor)),
                new CardDefinition(CardKind.Darkness, "DARKNESS", new CardAiProfile(CardAiRole.Disruptor)),
                new CardDefinition(CardKind.HeadlessBuddha, "BUDDHA HEAD", new CardAiProfile(CardAiRole.CounterPerson)),
                new CardDefinition(CardKind.Silence, "PEACE", new CardAiProfile(CardAiRole.Safe)),
                new CardDefinition(CardKind.GiantBuddha, "GIANT BUDDHA", new CardAiProfile(CardAiRole.Safe)),
                new CardDefinition(CardKind.Resolute, "RESOLUTE", new CardAiProfile(CardAiRole.Safe))
            });
        }
    }
}
