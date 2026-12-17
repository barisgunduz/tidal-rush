using UnityEngine;
using UnityEngine.UI;

// A numbered lens keeps each signal identifiable without audio or color.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class LanternGraphic : MaskableGraphic
{
    public int Shape { get; set; }
    public bool Lit { get; set; }
    public bool Stamped { get; set; }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        float unit = Mathf.Min(rectTransform.rect.width, rectTransform.rect.height) / 200f;
        int sides = Shape == 0 ? 48 : 4;
        float offset = Shape == 2 ? Mathf.PI / 4 : 0;
        float radius = Shape == 2 ? 90 : 76;
        Color32 slate = new Color32(30, 42, 69, 255);
        Color32 teal = new Color32(79, 209, 197, 255);
        Color32 ink = Lit ? new Color32(232, 236, 244, 255) : teal;

        void Bar(float halfWidth, float y, float h, float x = 0)
        {
            int n = mesh.currentVertCount;
            mesh.AddVert(new Vector2(x - halfWidth, y) * unit, ink, Vector2.zero);
            mesh.AddVert(new Vector2(x - halfWidth, y + h) * unit, ink, Vector2.zero);
            mesh.AddVert(new Vector2(x + halfWidth, y + h) * unit, ink, Vector2.zero);
            mesh.AddVert(new Vector2(x + halfWidth, y) * unit, ink, Vector2.zero);
            mesh.AddTriangle(n, n + 1, n + 2);
            mesh.AddTriangle(n, n + 2, n + 3);
        }
        Bar(18, 90, 9);
        Bar(48, 73, 10);
        Bar(48, -86, 10);
        for (int layer = 0; layer < 2; layer++)
        {
            int n = mesh.currentVertCount;
            Color32 fill = layer == 0 ? ink : Lit ? teal : slate;
            mesh.AddVert(Vector3.zero, fill, Vector2.zero);
            for (int i = 0; i < sides; i++)
            {
                float a = offset + 2 * Mathf.PI * i / sides;
                Vector2 point = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                mesh.AddVert(point * (radius - layer * (Lit ? 11 : 5)) * unit, fill, Vector2.zero);
                mesh.AddTriangle(n, n + 1 + i, n + 1 + (i + 1) % sides);
            }
        }
        if (!Stamped) return;
        // Lighthouse silhouette inside the earned journal seal.
        ink = Lit ? slate : new Color32(139, 147, 167, 255);
        Bar(22, -29, 5);
        Bar(10, -24, 30);
        Bar(16, 6, 5);
        Bar(3, 11, 10, -8);
        Bar(3, 11, 10, 8);
        Bar(13, 21, 5);
        Bar(6, 26, 5);
        Bar(7, 14, 3, -23);
        Bar(7, 14, 3, 23);
        ink = Lit ? teal : slate;
        Bar(3, -24, 10);
    }
}
