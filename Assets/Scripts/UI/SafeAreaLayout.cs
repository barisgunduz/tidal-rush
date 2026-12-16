using UnityEngine;
using UnityEngine.UI;

// Fit foreground controls to the safe area while their parent backdrop stays full screen.
[RequireComponent(typeof(RectTransform))]
public sealed class SafeAreaLayout : MonoBehaviour
{
    private RectTransform content;
    private CanvasScaler scaler;
    private Rect lastArea;
    private Vector2 lastSize;

    private void OnEnable()
    {
        content = (RectTransform)transform;
        scaler = GetComponentInParent<CanvasScaler>();
        lastSize = Vector2.zero;
        LateUpdate();
    }

    private void LateUpdate()
    {
        Rect area = Screen.safeArea;
        Vector2 size = ((RectTransform)content.parent).rect.size;
        if (area == lastArea && size == lastSize) return;
        if (area.width <= 0 || area.height <= 0 || size.x <= 0 || size.y <= 0) return;

        lastArea = area;
        lastSize = size;
        Vector2 units = new Vector2(size.x / Screen.width, size.y / Screen.height);
        Vector2 available = Vector2.Scale(area.size, units);
        Vector2 design = scaler.referenceResolution;
        float scale = Mathf.Min(available.x / design.x, available.y / design.y);
        content.anchorMin = content.anchorMax = Vector2.one * 0.5f;
        content.anchoredPosition = Vector2.Scale(area.center, units) - size * 0.5f;
        content.sizeDelta = new Vector2(design.x, available.y / scale);
        content.localScale = Vector3.one * scale;
    }
}
