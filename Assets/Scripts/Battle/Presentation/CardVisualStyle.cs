using System.Collections.Generic;
using InTheCave.Battle.Content;
using InTheCave.Battle.Core;
using UnityEngine;

/// <summary>卡面背景色。卡名/强度/效果文本来自 CardDefinition，不在这里重复。</summary>
public readonly struct CardVisualStyle
{
    public CardVisualStyle(Color background)
    {
        Background = background;
    }

    public Color Background { get; }
}

/// <summary>
/// 卡面颜色目录。默认值来自代码；分配了 CardCatalogSO 时由策划配置生成。
/// </summary>
public sealed class CardVisualCatalog
{
    public static readonly CardVisualStyle BackStyle = new CardVisualStyle(
        new Color(0.17f, 0.18f, 0.23f, 1f));

    private static readonly CardVisualCatalog DefaultInstance = CreateDefault();

    private readonly Dictionary<CardKind, CardVisualStyle> _styles;

    public CardVisualCatalog(
        CardVisualStyle back,
        IEnumerable<KeyValuePair<CardKind, CardVisualStyle>> styles)
    {
        Back = back;
        _styles = new Dictionary<CardKind, CardVisualStyle>();
        if (styles != null)
        {
            foreach (KeyValuePair<CardKind, CardVisualStyle> pair in styles)
            {
                _styles[pair.Key] = pair.Value;
            }
        }
    }

    public static CardVisualCatalog Default { get { return DefaultInstance; } }

    public CardVisualStyle Back { get; private set; }

    public CardVisualStyle Get(CardKind kind)
    {
        CardVisualStyle style;
        if (_styles.TryGetValue(kind, out style))
        {
            return style;
        }

        if (!ReferenceEquals(this, DefaultInstance) && DefaultInstance != null)
        {
            return DefaultInstance.Get(kind);
        }
        return Back;
    }

    public bool TryGet(CardKind kind, out CardVisualStyle style)
    {
        return _styles.TryGetValue(kind, out style);
    }

    /// <summary>从策划配置生成；缺失的牌回退到默认颜色。</summary>
    public static CardVisualCatalog From(CardCatalogSO catalog)
    {
        if (catalog == null || catalog.cards == null)
        {
            return Default;
        }

        List<KeyValuePair<CardKind, CardVisualStyle>> styles =
            new List<KeyValuePair<CardKind, CardVisualStyle>>();
        HashSet<CardKind> seen = new HashSet<CardKind>();

        foreach (CardDefinitionSO card in catalog.cards)
        {
            if (card == null || !seen.Add(card.kind))
            {
                continue;
            }
            styles.Add(new KeyValuePair<CardKind, CardVisualStyle>(
                card.kind,
                new CardVisualStyle(card.backgroundColor)));
        }

        return styles.Count > 0
            ? new CardVisualCatalog(BackStyle, styles)
            : Default;
    }

    private static CardVisualCatalog CreateDefault()
    {
        return new CardVisualCatalog(BackStyle, new[]
        {
            Pair(CardKind.Person, new Color(0.91f, 0.69f, 0.29f, 1f)),
            Pair(CardKind.Statue, new Color(0.44f, 0.66f, 0.86f, 1f)),
            Pair(CardKind.Corpse, new Color(0.48f, 0.55f, 0.44f, 1f)),
            Pair(CardKind.Fool, new Color(0.69f, 0.49f, 0.78f, 1f)),
            Pair(CardKind.Child, new Color(0.55f, 0.78f, 0.65f, 1f)),
            Pair(CardKind.Cave, new Color(0.45f, 0.35f, 0.65f, 1f)),
            Pair(CardKind.HeadlessBuddha, new Color(0.62f, 0.35f, 0.31f, 1f)),
            Pair(CardKind.Silence, new Color(0.55f, 0.60f, 0.63f, 1f)),
            Pair(CardKind.GiantBuddha, new Color(0.86f, 0.72f, 0.36f, 1f)),
            Pair(CardKind.Resolute, new Color(0.48f, 0.58f, 0.72f, 1f))
        });
    }

    private static KeyValuePair<CardKind, CardVisualStyle> Pair(CardKind kind, Color background)
    {
        return new KeyValuePair<CardKind, CardVisualStyle>(
            kind, new CardVisualStyle(background));
    }
}
