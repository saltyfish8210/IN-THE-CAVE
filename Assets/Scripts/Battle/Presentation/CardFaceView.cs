using InTheCave.Battle.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>卡面强度计算所需的当前环境。</summary>
public readonly struct CardStrengthInput
{
    public CardStrengthInput(int hope, int faith, int maxFaith, int resolutePlays)
    {
        Hope = hope;
        Faith = faith;
        MaxFaith = maxFaith;
        ResolutePlays = resolutePlays;
    }

    public int Hope { get; }
    public int Faith { get; }
    public int MaxFaith { get; }
    public int ResolutePlays { get; }
}

/// <summary>
/// 纯色卡面：颜色/短描述来自 CardVisualCatalog，卡名来自 BattleText。
/// SetVisible 是唯一的激活入口；SetFaceUp/SetFaceDown 只改视觉。
/// </summary>
public sealed class CardFaceView
{
    private static readonly Color SelectedColor = new Color(1f, 0.92f, 0.4f, 1f);
    private static readonly Color Transparent = new Color(1f, 1f, 1f, 0f);

    private readonly Image _background;
    private readonly Image _outline;
    private readonly Image _strengthBadge;
    private readonly TMP_Text _label;
    private readonly TMP_Text _strength;
    private readonly TMP_Text _description;
    private readonly CardCatalog _cards;
    private readonly CardVisualCatalog _visuals;

    public CardFaceView(
        Transform parent,
        string name,
        Vector2 size,
        Vector2 anchoredPos,
        CardCatalog cards,
        CardVisualCatalog visuals,
        bool interactive = true)
    {
        _cards = cards ?? CardCatalog.Default;
        _visuals = visuals ?? CardVisualCatalog.Default;
        GameObject root = new GameObject(name, typeof(RectTransform), typeof(Image));
        root.transform.SetParent(parent, false);

        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPos;

        _background = root.GetComponent<Image>();
        _background.color = _visuals.Back.Background;
        _background.raycastTarget = interactive;

        if (interactive)
        {
            Button = root.AddComponent<Button>();
            Button.targetGraphic = _background;
        }

        _outline = BattleUiFactory.CreateImage(
            root.transform, "Outline", Transparent, size, Vector2.zero);
        BattleUiFactory.Stretch(_outline.rectTransform, -4f);

        _label = BattleUiFactory.CreateText(
            root.transform,
            "Label",
            "?",
            BattleUiTheme.CardLabelSize,
            Color.white,
            new Vector2(size.x - 20f, size.y * 0.45f),
            new Vector2(0f, size.y * 0.12f),
            TextAlignmentOptions.Center);

        _strengthBadge = BattleUiFactory.CreateImage(
            root.transform,
            "StrengthBadge",
            new Color(0f, 0f, 0f, 0.55f),
            new Vector2(64f, 34f),
            Vector2.zero);
        RectTransform badgeRect = _strengthBadge.rectTransform;
        badgeRect.anchorMin = new Vector2(1f, 1f);
        badgeRect.anchorMax = new Vector2(1f, 1f);
        badgeRect.pivot = new Vector2(1f, 1f);
        badgeRect.anchoredPosition = new Vector2(-6f, -6f);

        _strength = BattleUiFactory.CreateText(
            _strengthBadge.transform,
            "Strength",
            string.Empty,
            BattleUiTheme.CardStrengthSize,
            Color.white,
            new Vector2(64f, 34f),
            Vector2.zero,
            TextAlignmentOptions.Center);

        _description = BattleUiFactory.CreateText(
            root.transform,
            "Description",
            string.Empty,
            BattleUiTheme.CardDescriptionSize,
            new Color(1f, 1f, 1f, 0.85f),
            new Vector2(size.x - 6f, size.y * 0.5f),
            new Vector2(0f, -size.y * 0.27f),
            TextAlignmentOptions.Center);
        _description.font = BattleUiFactory.ResolveDescriptionFont();
        _description.lineSpacing = BattleUiTheme.CardDescriptionLineSpacing;

        Root = root;
        SetFaceDown();
    }

    public GameObject Root { get; private set; }
    public Button Button { get; private set; }

    public void SetFaceUp(CardKind kind, CardStrengthInput input)
    {
        CardDefinition definition = ApplyFace(kind);
        int strength = CardStrengthPreview.Evaluate(
            definition, input.Hope, input.Faith, input.MaxFaith, input.ResolutePlays);
        _strength.text = strength.ToString();
    }

    /// <summary>揭示已结算的一对时，直接显示本对实际使用的强度。</summary>
    public void SetFaceUpResolved(CardKind kind, int strength)
    {
        ApplyFace(kind);
        _strength.text = strength.ToString();
    }

    public void SetFaceDown()
    {
        _background.color = _visuals.Back.Background;
        _label.text = "?";
        _strength.text = string.Empty;
        _description.text = string.Empty;
    }

    private CardDefinition ApplyFace(CardKind kind)
    {
        CardVisualStyle style = _visuals.Get(kind);
        _background.color = style.Background;

        CardDefinition definition = _cards.Get(kind);
        _label.text = BattleLocalization.CardName(kind);

        string description = "强度：" + BattleLocalization.StrengthText(definition);
        string effect = BattleLocalization.EffectText(definition);
        if (!string.IsNullOrEmpty(effect) && effect != "无")
        {
            description += "\n效果：" + effect;
        }
        if (definition.IsBuddhaClass)
        {
            description += "\n佛像类";
        }
        _description.text = description;
        return definition;
    }

    public void SetVisible(bool visible)
    {
        Root.SetActive(visible);
    }

    public void SetStrengthBadgeVisible(bool visible)
    {
        _strengthBadge.gameObject.SetActive(visible);
    }

    public void SetSelected(bool selected)
    {
        _outline.color = selected ? SelectedColor : Transparent;
    }

    public void SetInteractable(bool interactable)
    {
        if (Button != null)
        {
            Button.interactable = interactable;
        }
    }
}
