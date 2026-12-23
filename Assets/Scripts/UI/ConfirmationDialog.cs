using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Retain the scene's safe area and button callbacks.
public sealed class ConfirmationDialog : JournalView
{
    private CanvasGroup menu;
    private bool wasInteractable;

    public static void Bind(GameObject overlay, Button source, Button confirm, Button cancel, bool reset = false)
    {
        if (!overlay || !source || !confirm || !cancel) return;
        var dialog = overlay.AddComponent<ConfirmationDialog>();
        dialog.panel = (RectTransform)overlay.transform.Find("SafeArea");
        var parent = source.transform.parent;
        if (!parent.TryGetComponent(out dialog.menu))
            dialog.menu = parent.gameObject.AddComponent<CanvasGroup>();
        overlay.GetComponent<Image>().color = Navy;
        dialog.ShowSea((RectTransform)overlay.transform, "Background");
        VoyageMotion.AddSea(overlay.transform);
        var icon = Instantiate(source.transform.Find("Icon").GetComponent<Image>(), dialog.panel);
        icon.rectTransform.sizeDelta = Vector2.one * 100;
        icon.rectTransform.anchoredPosition = Vector2.up * 420;
        icon.preserveAspect = true;
        icon.color = Teal;
        icon.raycastTarget = false;

        var heading = dialog.panel.Find("Heading").GetComponent<TextMeshProUGUI>();
        heading.text = reset ? "RESET PROGRESS?" : "QUIT GAME?";
        heading.rectTransform.sizeDelta = new Vector2(828, 100);
        heading.rectTransform.anchoredPosition = Vector2.up * 276;
        heading.fontSize = 68;
        heading.color = White;
        heading.raycastTarget = false;
        Bar(dialog.panel, 630, 3, 196, Teal);

        var message = dialog.panel.Find("Subtext").GetComponent<TextMeshProUGUI>();
        message.textWrappingMode = TextWrappingModes.Normal;
        message.text = reset
            ? "You will start again at level 1.\nYour stars, records, card backs, badges\nand journal pages will be lost.\nThis cannot be undone."
            : "Your progress is saved on this device.";
        message.rectTransform.sizeDelta = new Vector2(774, 232);
        message.rectTransform.anchoredPosition = Vector2.up * 48;
        message.fontSize = 36;
        message.color = White;
        message.raycastTarget = false;
        StyleButton(confirm, source, reset ? "RESET PROGRESS" : "QUIT GAME", -172, White);
        StyleButton(cancel, source, "CANCEL", -303, Teal);
    }

    private static void StyleButton(Button button, Button source, string text, float y, Color ink)
    {
        var rect = (RectTransform)button.transform;
        rect.sizeDelta = ((RectTransform)source.transform).sizeDelta;
        rect.anchoredPosition = Vector2.up * y;
        var original = button.GetComponent<Image>();
        original.raycastTarget = false;
        original.enabled = false;
        foreach (string layer in new[] { "Backdrop", "Fill", "Border" })
        {
            var art = Instantiate(source.transform.Find(layer).GetComponent<Image>(), rect);
            art.raycastTarget = layer == "Fill";
            if (art.raycastTarget) button.targetGraphic = art;
        }
        button.colors = source.colors;
        var label = rect.Find("Label").GetComponent<TextMeshProUGUI>();
        label.transform.SetAsLastSibling();
        label.text = text;
        label.color = ink;
        label.fontStyle = FontStyles.Normal;
        label.fontSize = 38;
        label.raycastTarget = false;
    }

    private void OnEnable()
    {
        if (!menu) return;
        wasInteractable = menu.interactable;
        menu.interactable = false;
    }

    private void OnDisable()
    {
        if (menu) menu.interactable = wasInteractable;
    }
}
