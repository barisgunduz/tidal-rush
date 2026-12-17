using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Lives under the HUD so pause hides the wave and scaled time freezes its phase.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class RushWave : MaskableGraphic
{
    private float phase = 1f;
    private TextMeshProUGUI bonus;
    private bool still;

    public void Play()
    {
        if (!bonus)
        {
            bonus = new GameObject("Bonus", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            bonus.rectTransform.SetParent(transform, false);
            bonus.font = GetComponentInParent<TextMeshProUGUI>().font;
            bonus.alignment = TextAlignmentOptions.Center;
            bonus.fontSize = 52;
            bonus.raycastTarget = false;
            bonus.text = "+2s";
        }
        still = VoyageMotion.Reduced;
        phase = 0;
        bonus.color = color;
        SetVerticesDirty();
    }

    private void Update()
    {
        if (phase >= 1f) return;
        phase = Mathf.Min(1f, phase + Time.deltaTime / 0.85f);
        bonus.rectTransform.anchoredPosition = new Vector2(335, still ? 0 : phase * 34);
        bonus.alpha = Mathf.Clamp01(3f * (1f - phase));
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if (phase >= 1f || still) return;
        Color tint = color;
        tint.a = 0.72f * (1f - phase);
        float width = GetComponentInParent<Canvas>().rootCanvas.GetComponent<RectTransform>().rect.width;
        for (int i = 0; i <= 64; i++)
        {
            float x = i / 64f;
            float y = 42 + 320 * phase + 20 * Mathf.Sin((x - phase) * 12f);
            Vector2 p = new Vector2((x - 0.5f) * width, y);
            mesh.AddVert(p, tint, Vector2.zero);
            mesh.AddVert(p + Vector2.up * 7, tint, Vector2.zero);
            if (i == 0) continue;
            int n = i * 2;
            mesh.AddTriangle(n - 2, n - 1, n);
            mesh.AddTriangle(n, n - 1, n + 1);
        }
    }
}
