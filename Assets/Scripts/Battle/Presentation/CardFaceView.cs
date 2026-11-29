using InTheCave.Battle.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
    private readonly TMP_Text _label;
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
            26,
            Color.white,
            new Vector2(size.x - 20f, size.y * 0.45f),
            new Vector2(0f, size.y * 0.12f),
            TextAlignmentOptions.Center);

        _description = BattleUiFactory.CreateText(
            root.transform,
            "Description",
            string.Empty,
            15,
            new Color(1f, 1f, 1f, 0.85f),
            new Vector2(size.x - 16f, size.y * 0.4f),
            new Vector2(0f, -size.y * 0.25f),
            TextAlignmentOptions.Center);

        Root = root;
        SetFaceDown();
    }

    public GameObject Root { get; private set; }
    public Button Button { get; private set; }

    public void SetFaceUp(CardKind kind)
    {
        CardVisualStyle style = _visuals.Get(kind);
        _background.color = style.Background;

        CardDefinition definition = _cards.Get(kind);
        _label.text = definition.DisplayName;
        _description.text = "STR: " + definition.StrengthDescription
                            + "\nEFFECT: "
                            + (string.IsNullOrEmpty(definition.EffectDescription)
                                ? "none"
                                : definition.EffectDescription);
    }

    public void SetFaceDown()
    {
        _background.color = _visuals.Back.Background;
        _label.text = "?";
        _description.text = string.Empty;
    }

    public void SetVisible(bool visible)
    {
        Root.SetActive(visible);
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
