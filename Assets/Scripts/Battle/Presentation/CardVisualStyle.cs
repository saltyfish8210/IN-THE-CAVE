using System.Collections.Generic;
using InTheCave.Battle.Content;
using InTheCave.Battle.Core;
using UnityEngine;

/// <summary>卡面颜色与短描述。</summary>
public readonly struct CardVisualStyle
{
    public CardVisualStyle(Color background, string description)
    {
        Background = background;
        Description = description;
    }

    public Color Background { get; }
    public string Description { get; }
}

/// <summary>
/// 卡面样式目录。默认值来自代码；分配了 CardCatalogSO 时由策划配置生成。
/// 做成实例而不是纯静态，避免“启动时改全局静态状态”的隐式依赖。
/// </summary>
public sealed class CardVisualCatalog
{
    public static readonly CardVisualStyle BackStyle = new CardVisualStyle(
        new Color(0.17f, 0.18f, 0.23f, 1f), string.Empty);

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

        // 部分配置缺失时回退到代码默认样式，而不是直接变成卡背。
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

    /// <summary>从策划配置生成；缺失的牌回退到 Back。</summary>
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
                new CardVisualStyle(card.backgroundColor, card.soloDescription)));
        }

        return styles.Count > 0
            ? new CardVisualCatalog(BackStyle, styles)
            : Default;
    }

    private static CardVisualCatalog CreateDefault()
    {
        return new CardVisualCatalog(BackStyle, new[]
        {
            Pair(CardKind.Person, new Color(0.91f, 0.69f, 0.29f, 1f), "no solo effect"),
            Pair(CardKind.Statue, new Color(0.44f, 0.66f, 0.86f, 1f), "no solo effect"),
            Pair(CardKind.Corpse, new Color(0.48f, 0.55f, 0.44f, 1f), "self -1 FAITH"),
            Pair(CardKind.Fool, new Color(0.69f, 0.49f, 0.78f, 1f), "opponent +1 FAITH"),
            Pair(CardKind.Child, new Color(0.55f, 0.78f, 0.65f, 1f), "no solo effect"),
            Pair(CardKind.Darkness, new Color(0.30f, 0.22f, 0.38f, 1f), "self -1 FAITH\nopponent -2 FAITH"),
            Pair(CardKind.HeadlessBuddha, new Color(0.62f, 0.35f, 0.31f, 1f), "no solo effect"),
            Pair(CardKind.Silence, new Color(0.55f, 0.60f, 0.63f, 1f), "no solo effect"),
            Pair(CardKind.GiantBuddha, new Color(0.86f, 0.72f, 0.36f, 1f), "self +1 FAITH"),
            Pair(CardKind.Resolute, new Color(0.48f, 0.58f, 0.72f, 1f), "no solo effect")
        });
    }

    private static KeyValuePair<CardKind, CardVisualStyle> Pair(
        CardKind kind,
        Color background,
        string description)
    {
        return new KeyValuePair<CardKind, CardVisualStyle>(
            kind, new CardVisualStyle(background, description));
    }
}
