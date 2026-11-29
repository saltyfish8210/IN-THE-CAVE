using System;
using System.Collections.Generic;

namespace InTheCave.Battle.Core
{
    /// <summary>CardEffectKind → 规则实例。新增效果时在 Default 里注册。</summary>
    public sealed class CardEffectRegistry
    {
        private readonly Dictionary<CardEffectKind, ICardPairEffect> _effects;

        public static CardEffectRegistry Default { get; } = CreateDefault();

        public CardEffectRegistry(IEnumerable<ICardPairEffect> effects)
        {
            if (effects == null) throw new ArgumentNullException(nameof(effects));

            _effects = new Dictionary<CardEffectKind, ICardPairEffect>();
            foreach (ICardPairEffect effect in effects)
            {
                if (effect == null) throw new ArgumentException("Effect cannot be null.", nameof(effects));
                if (_effects.ContainsKey(effect.Kind))
                {
                    throw new ArgumentException("Duplicate effect kind: " + effect.Kind, nameof(effects));
                }
                _effects.Add(effect.Kind, effect);
            }
        }

        public bool TryGet(CardEffectKind kind, out ICardPairEffect effect)
        {
            return _effects.TryGetValue(kind, out effect);
        }

        public ICardPairEffect Get(CardEffectKind kind)
        {
            ICardPairEffect effect;
            if (!_effects.TryGetValue(kind, out effect))
            {
                throw new InvalidOperationException("No effect registered for " + kind + ".");
            }
            return effect;
        }

        public bool Contains(CardEffectKind kind)
        {
            return _effects.ContainsKey(kind);
        }

        private static CardEffectRegistry CreateDefault()
        {
            return new CardEffectRegistry(new ICardPairEffect[]
            {
                new NoOpCardEffect(),
                new CorpseBeatsBuddhaEffect(),
                new ChildLosesToCorpseEffect(),
                new CaveSwapPairResultEffect(),
                new HeadlessBuddhaOpponentFaithLossEffect(),
                new PeaceReduceBaseFaithLossEffect(),
                new GiantBuddhaFaithBeforeStrengthEffect(),
                new ResoluteEffect()
            });
        }
    }
}
