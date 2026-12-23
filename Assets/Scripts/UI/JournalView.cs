using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public abstract class JournalView : MonoBehaviour
{
    protected static readonly Color32 Teal = new(79, 209, 197, 255);
    protected static readonly Color32 White = new(232, 236, 244, 255);
    protected static readonly Color32 Navy = new(15, 20, 32, 255);
    protected TMP_FontAsset headingFont, bodyFont;
    protected RectTransform panel;

    private Image journalSea;

    protected void ShowSea(RectTransform overlay, string background = "Lighthouse")
    {
        if (!journalSea)
        {
            var sea = Rect(overlay, "JournalSea", 0, 0, 0, 0);
            sea.SetAsFirstSibling();
            sea.pivot = new Vector2(1, 0.5f);
            journalSea = sea.gameObject.AddComponent<Image>();
            journalSea.sprite = overlay.parent.Find(background).GetComponent<Image>().sprite;
            journalSea.raycastTarget = false;
            journalSea.color = new Color(1, 1, 1, 0.58f);
            var fit = sea.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectRatio = journalSea.sprite.rect.width / journalSea.sprite.rect.height;
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        }
        journalSea.gameObject.SetActive(true);
    }

    protected static RectTransform Bar(Transform parent, float width, float height, float y, Color color)
    {
        var bar = Rect(parent, "Line", width, height, 0, y);
        var image = bar.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return bar;
    }

    protected void HideSea()
    {
        if (journalSea) journalSea.gameObject.SetActive(false);
    }

    protected static RectTransform Rect(Transform parent, string id, float w, float h, float x, float y)
    {
        var rect = new GameObject(id, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.gameObject.layer = parent.gameObject.layer;
        rect.SetParent(parent, false);
        rect.sizeDelta = new Vector2(w, h);
        rect.anchoredPosition = new Vector2(x, y);
        return rect;
    }

    protected TextMeshProUGUI Label(Transform parent, string text, float y, float size,
        float width = 880, bool body = false)
    {
        var label = Rect(parent, "Caption", width, body ? 220 : size * 1.6f, 0, y)
            .gameObject.AddComponent<TextMeshProUGUI>();
        label.font = body ? bodyFont : headingFont;
        label.alignment = TextAlignmentOptions.Center;
        label.color = White;
        label.text = text;
        label.fontSize = size;
        label.raycastTarget = false;
        return label;
    }

    protected LanternGraphic Lamp(Transform parent, int index, float x, float y, float size)
    {
        var lamp = Rect(parent, "Lantern" + (index + 1), size, size, x, y)
            .gameObject.AddComponent<LanternGraphic>();
        lamp.Shape = index;
        lamp.raycastTarget = false;
        if (parent == panel)
            Label(lamp.transform, (index + 1).ToString(), 0, 58, 100);
        return lamp;
    }

    protected static void Tap(RectTransform rect, UnityAction callback)
    {
        Graphic target = rect.GetComponent<LanternGraphic>();
        if (!target)
        {
            target = rect.gameObject.AddComponent<Image>();
            target.color = Color.clear;
        }
        target.raycastTarget = true;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = target;
        button.onClick.AddListener(callback);
    }

    protected Button Control(Button source, string id, float y, UnityAction callback)
    {
        var button = Instantiate(source, panel);
        button.name = id;
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(callback);
        var rect = (RectTransform)button.transform;
        rect.anchorMin = rect.anchorMax = Vector2.one * 0.5f;
        rect.anchoredPosition = Vector2.up * y;
        var content = button.GetComponent<ButtonContent>();
        content.SetWidth(630);
        content.Icon.gameObject.SetActive(false);
        content.Label.rectTransform.anchoredPosition = Vector2.zero;
        content.Label.rectTransform.sizeDelta = new Vector2(600, 72);
        content.Label.fontSize = 38;
        return button;
    }
}
