using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>运行时构建 uGUI/TMP 的小工具集，保持项目 1920x1080 的 UI 约定。</summary>
public static class BattleUiFactory
{
    private static TMP_FontAsset _font;
    private static bool _fontResolved;
    private static TMP_FontAsset _descriptionFont;
    private static bool _descriptionFontResolved;

    public static Canvas CreateCanvas(Transform parent, string name)
    {
        GameObject go = new GameObject(name,
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.transform.SetParent(parent, false);

        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = BattleUiConstants.CanvasSortingOrder;

        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = BattleUiConstants.ReferenceResolution;
        scaler.matchWidthOrHeight = 0.5f;

        return canvas;
    }

    public static Image CreateImage(
        Transform parent, string name, Color color, Vector2 size, Vector2 anchoredPos)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPos;

        return image;
    }

    public static TMP_Text CreateText(
        Transform parent,
        string name,
        string content,
        int fontSize,
        Color color,
        Vector2 size,
        Vector2 anchoredPos,
        TextAlignmentOptions alignment)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.enableWordWrapping = true;
        text.raycastTarget = false;

        TMP_FontAsset font = ResolveFont();
        if (font != null)
        {
            text.font = font;
        }

        RectTransform rect = text.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPos;

        return text;
    }

    public static Button CreateButton(
        Transform parent,
        string name,
        string label,
        Vector2 size,
        Vector2 anchoredPos,
        out TMP_Text labelText)
    {
        GameObject go = new GameObject(name,
            typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);

        Image image = go.GetComponent<Image>();
        image.color = BattleUiTheme.Button;
        image.raycastTarget = true;

        Button button = go.GetComponent<Button>();
        button.targetGraphic = image;

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPos;

        labelText = CreateText(
            go.transform,
            "Label",
            label,
            BattleUiTheme.ButtonSize,
            Color.white,
            size,
            Vector2.zero,
            TextAlignmentOptions.Center);

        RectTransform labelRect = labelText.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(8f, 4f);
        labelRect.offsetMax = new Vector2(-8f, -4f);

        return button;
    }

    public static void Stretch(RectTransform rect, float padding)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(padding, padding);
        rect.offsetMax = new Vector2(-padding, -padding);
    }

    public static void EnsureEventSystem()
    {
        if (EventSystem.current == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }
    }

    /// <summary>Card descriptions use the same CJK pixel face as the rest of the battle UI.</summary>
    public static TMP_FontAsset ResolveDescriptionFont()
    {
        if (_descriptionFontResolved) return _descriptionFont;
        _descriptionFontResolved = true;

        _descriptionFont = ResolveFont();
        return _descriptionFont;
    }

    private static TMP_FontAsset ResolveFont()
    {
        if (_fontResolved) return _font;
        _fontResolved = true;

        // Chinese battle copy needs the pixel font with CJK glyphs.
        _font = Resources.Load<TMP_FontAsset>("Fonts & Materials/HYPixel11pxJ-2 SDF");
        if (_font == null)
        {
            _font = Resources.Load<TMP_FontAsset>("Fonts & Materials/Silkscreen-Regular SDF");
        }
        if (_font == null)
        {
            _font = TMP_Settings.defaultFontAsset;
        }
        if (_font == null)
        {
            _font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        }

        ConfigureFont(_font);
        return _font;
    }

    /// <summary>
    /// Allow TMP to grow extra atlases for the large CJK set, and add a full
    /// Chinese fallback so an unusual glyph never renders as a blank box.
    /// </summary>
    private static void ConfigureFont(TMP_FontAsset font)
    {
        if (font == null) return;

        font.isMultiAtlasTexturesEnabled = true;

        TMP_FontAsset fallback = Resources.Load<TMP_FontAsset>(
            "Fonts & Materials/阿里巴巴普惠体 SDF");
        if (fallback == null || fallback == font) return;

        fallback.isMultiAtlasTexturesEnabled = true;
        if (font.fallbackFontAssetTable == null)
        {
            font.fallbackFontAssetTable = new List<TMP_FontAsset>();
        }
        if (!font.fallbackFontAssetTable.Contains(fallback))
        {
            font.fallbackFontAssetTable.Add(fallback);
        }
    }
}
