using UnityEngine;
using UnityEngine.UI;

// One masked strip behind the buttons. Node positions are local to the same content rect.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class LevelRouteGraphic : MaskableGraphic
{
    private const int Steps = 32;
    private RectTransform[] nodes;
    private int unlockedLevel;
    private float reveal = 1;

    public void Reveal(int level)
    {
        unlockedLevel = level;
        reveal = VoyageMotion.Reduced ? 1 : 0;
        SetVerticesDirty();
    }

    private void Update()
    {
        if (reveal >= 1) return;
        reveal = Mathf.Min(1, reveal + Time.unscaledDeltaTime / 0.32f);
        SetVerticesDirty();
    }

    public void Bind(RectTransform[] points, int unlocked)
    {
        nodes = points;
        unlockedLevel = unlocked;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if (nodes == null) return;

        for (int i = 1; i < nodes.Length; i++)
        {
            Vector2 start = nodes[i - 1].localPosition;
            Vector2 end = nodes[i].localPosition;
            bool reached = i < unlockedLevel;
            Color32 tint = reached ? new Color32(79, 209, 197, 255) : new Color32(139, 147, 167, 160);
            bool turn = i == nodes.Length - 1 ||
                (end.x - start.x) * (nodes[i + 1].localPosition.x - end.x) < 0;
            bool drawing = i == unlockedLevel - 1 && reveal < 1;
            if (drawing) AddBend(mesh, start, end, turn, new Color32(139, 147, 167, 160), 4);
            AddBend(mesh, start, end, turn, tint, reached ? 6f : 4f, drawing ? reveal : 1);
        }
    }

    private void AddBend(VertexHelper mesh, Vector2 start, Vector2 end, bool turn, Color32 tint, float radius, float progress = 1)
    {
        // Horizontal tangents keep the line away from the marker above each button.
        Vector2 direction = Vector2.right * Mathf.Sign(end.x - start.x);
        float width = rectTransform.rect.width;
        Vector2 a = start + direction * width * (turn ? 0.28f : 0.14f);
        Vector2 b = end + direction * width * (turn ? 0.35f : -0.06f);
        Color32 edge = tint;
        edge.a = 0;
        for (int step = 0; step <= Steps; step++)
        {
            float t = step / (float)Steps * progress;
            float u = 1f - t;
            Vector2 point = u * u * u * start + 3f * u * u * t * a + 3f * u * t * t * b + t * t * t * end;
            Vector2 tangent = u * u * (a - start) + 2f * u * t * (b - a) + t * t * (end - b);
            Vector2 normal = Vector2.Perpendicular(tangent).normalized;
            int index = mesh.currentVertCount;
            mesh.AddVert(point - normal * (radius + 1f), edge, Vector2.zero);
            mesh.AddVert(point - normal * radius, tint, Vector2.zero);
            mesh.AddVert(point + normal * radius, tint, Vector2.zero);
            mesh.AddVert(point + normal * (radius + 1f), edge, Vector2.zero);
            if (step == 0) continue;

            for (int j = index; j < index + 3; j++)
            {
                mesh.AddTriangle(j - 4, j - 3, j);
                mesh.AddTriangle(j, j - 3, j + 1);
            }
        }
    }
}
