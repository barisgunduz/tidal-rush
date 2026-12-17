using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public static class VoyageMotion
{
    private const string Key = "TidalRush.ReduceMotion";
    public static bool Reduced => PlayerPrefs.GetInt(Key, 0) != 0;

    public static void SetReduced(bool value)
    {
        PlayerPrefs.SetInt(Key, value ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void Enter(MonoBehaviour owner, GameObject view)
    {
        if (Reduced) return;
        if (!view.TryGetComponent(out CanvasGroup group))
            group = view.AddComponent<CanvasGroup>();
        owner.StartCoroutine(Fade(group));
    }

    private static IEnumerator Fade(CanvasGroup group)
    {
        // Leave raycast and interactable flags alone, even on the first frame.
        for (float t = 0; t < 0.2f; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.SmoothStep(0.52f, 1, t / 0.2f);
            yield return null;
        }
        group.alpha = 1;
    }

    public static IEnumerator Accent(Transform item, float delay)
    {
        if (Reduced) yield break;
        Vector3 start = item.localScale;
        for (float t = -delay; t < 0.26f; t += Time.unscaledDeltaTime)
        {
            if (t >= 0) item.localScale = start * (1 + 0.08f * Mathf.Sin(Mathf.PI * t / 0.26f));
            yield return null;
        }
        item.localScale = start;
    }

    public static void AddSea(Transform parent)
    {
        var sea = new GameObject("Waterlines", typeof(RectTransform), typeof(Waterlines))
            .GetComponent<Waterlines>();
        sea.gameObject.layer = parent.gameObject.layer;
        sea.raycastTarget = false;
        var rect = sea.rectTransform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.right;
        rect.pivot = new Vector2(0.5f, 0);
        rect.sizeDelta = new Vector2(0, 88);
    }
}
