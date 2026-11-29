using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace InTheCave.Battle.Core
{
    /// <summary>
    /// 卡牌元数据目录。新增卡牌时注册 CardDefinition；默认定义来自 CardDefinitionDefaults。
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
            return new CardCatalog(CardDefinitionDefaults.CreateAll());
        }
    }
}
