using UnityEngine;
using UnityEngine.UI;

// Keep the existing settings button hit area and replace only its artwork.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class SettingsGlyph : MaskableGraphic
{
    public static void Attach(Image icon)
    {
        icon.enabled = false;
        var glyph = new GameObject("Cog", typeof(RectTransform)).AddComponent<SettingsGlyph>();
        glyph.gameObject.layer = icon.gameObject.layer;
        glyph.rectTransform.SetParent(icon.transform, false);
        glyph.rectTransform.sizeDelta = icon.rectTransform.rect.size;
        glyph.color = icon.color;
        glyph.raycastTarget = false;
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        const int segments = 64;
        float radius = rectTransform.rect.width * 0.5f;
        for (int i = 0; i <= segments; i++)
        {
            float angle = i * 2 * Mathf.PI / segments;
            Vector2 spoke = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            float rim = i % 8 < 4 ? 1 : 0.76f;
            mesh.AddVert(spoke * 0.34f, color, Vector2.zero);
            mesh.AddVert(spoke * rim, color, Vector2.zero);
            if (i == 0) continue;
            int n = 2 * i;
            mesh.AddTriangle(n - 2, n - 1, n);
            mesh.AddTriangle(n, n - 1, n + 1);
        }
    }
}
