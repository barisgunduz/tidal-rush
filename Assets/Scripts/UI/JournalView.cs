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
