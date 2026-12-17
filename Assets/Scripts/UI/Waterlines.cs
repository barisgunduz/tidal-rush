using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public sealed class Waterlines : MaskableGraphic
{
    private float phase;
    private bool still;
    protected override void OnEnable()
    {
        base.OnEnable();
        still = VoyageMotion.Reduced;
    }

    private void Update()
    {
        if (still || Time.time - phase < 1f / 30) return;
        phase = Time.time;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Rect bounds = rectTransform.rect;
        for (int line = 0; line < 3; line++)
        {
            Color32 tint = new Color32(79, 209, 197, (byte)(32 + line * 12));
            for (int i = 0; i <= 80; i++)
            {
                float u = i / 80f;
                tint.a = (byte)((32 + line * 12) * Mathf.Clamp01(9 * Mathf.Min(u, 1 - u)));
                float y = 24 + line * 16 + 12 * Mathf.Sin(u * 14 + phase * 0.45f + line * 0.6f)
                    + 5 * Mathf.Sin(u * 24 - phase * 0.64f);
                Vector2 p = new Vector2(bounds.xMin + u * bounds.width, y);
                int n = mesh.currentVertCount;
                mesh.AddVert(p, tint, Vector2.zero);
                mesh.AddVert(p + Vector2.up * 1.7f, tint, Vector2.zero);
                if (i == 0) continue;
                mesh.AddTriangle(n - 2, n - 1, n);
                mesh.AddTriangle(n, n - 1, n + 1);
            }
        }
    }
}
