using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public sealed class MenuHarbor : MaskableGraphic
{
    // Lens location in bg_menu_harbor, measured from the lower left.
    private static readonly Vector2 Lens = new Vector2(808f / 941, 1 - 483f / 1672);
    private RectTransform logo;
    private Vector2 rest;
    private float elapsed;
    private float nextFrame;
    private bool still;

    public static void Attach(Image background, RectTransform logo)
    {
        // Envelope cropping around this pivot keeps the lighthouse in view.
        background.rectTransform.pivot = Lens;
        var fit = background.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectRatio = background.sprite.rect.width / background.sprite.rect.height;
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;

        var light = new GameObject("HarborLight", typeof(RectTransform), typeof(MenuHarbor))
            .GetComponent<MenuHarbor>();
        light.gameObject.layer = background.gameObject.layer;
        light.raycastTarget = false;
        light.logo = logo;
        light.rest = logo.anchoredPosition;
        light.still = VoyageMotion.Reduced;
        var rect = light.rectTransform;
        rect.SetParent(background.transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
    }

    private void Update()
    {
        if (still || Time.unscaledTime < nextFrame) return;
        nextFrame = Time.unscaledTime + 1f / 30;
        elapsed = Time.unscaledTime - start;
        logo.anchoredPosition = rest + Vector2.up * (5 * Mathf.Sin(elapsed));
        SetVerticesDirty();
    }

    private float start;

    protected override void OnEnable()
    {
        base.OnEnable();
        start = Time.unscaledTime;
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Rect art = rectTransform.rect;
        Vector2 source = Rect.NormalizedToPoint(art, Lens);
        float unit = art.width / 941;
        float sweep = Mathf.Sin(elapsed * 0.64f);
        float intensity = 1 - 0.6f * sweep * sweep;
        // Feather both the sides and the far end of the beam.
        for (int i = 0; i <= 24; i++)
        {
            float t = i / 24f;
            float distance = (12 + 740 * t) * unit;
            Vector2 center = source + new Vector2(-distance, distance * (0.06f + sweep * 0.24f));
            float radius = 7 * unit + distance * (0.13f + 0.04f * sweep);
            for (int j = -6; j <= 6; j++)
            {
                float v = j / 6f;
                float opacity = intensity * (1 - t) * (1 - t) * Mathf.Pow(1 - v * v, 2);
                int n = mesh.currentVertCount;
                mesh.AddVert(center + Vector2.up * (radius * v), Tint(96 * opacity), Vector2.zero);
                if (i == 0 || j == -6) continue;
                mesh.AddTriangle(n - 14, n - 13, n);
                mesh.AddTriangle(n - 14, n, n - 1);
            }
        }

        // Broken highlights widen towards the foreground.
        for (int i = 0; i < 48; i++)
        {
            float depth = i / 48f;
            float phase = elapsed * 2.1f + i * 1.73f;
            float x = 783 - 55 * depth + (42 + 74 * depth) * Mathf.Sin(i * 14.7f);
            float y = 655 - 520 * depth + 3 * Mathf.Sin(phase);
            Vector2 point = art.min + new Vector2(x, y) * unit;
            float width = (10 + depth * 25) * unit;
            int n = mesh.currentVertCount;
            mesh.AddVert(point, Tint(160 * intensity * Mathf.Pow(Mathf.Cos(phase), 6)), Vector2.zero);
            mesh.AddVert(point + Vector2.left * width, Tint(0), Vector2.zero);
            mesh.AddVert(point + Vector2.up * 2 * unit, Tint(0), Vector2.zero);
            mesh.AddVert(point + Vector2.right * width, Tint(0), Vector2.zero);
            mesh.AddVert(point + Vector2.down * 2 * unit, Tint(0), Vector2.zero);
            for (int k = 0; k < 4; k++)
                mesh.AddTriangle(n, n + k + 1, n + (k + 1) % 4 + 1);
        }
    }

    private static Color32 Tint(float alpha) => new Color32(232, 236, 244, (byte)alpha);
}
