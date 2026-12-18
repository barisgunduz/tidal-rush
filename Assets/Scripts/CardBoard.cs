using System.Collections.Generic;
using UnityEngine;

// Resize the entire grid so an active card flip keeps its local animation scale.
public sealed class CardBoard
{
    private readonly Transform root;
    private readonly Camera camera;
    private readonly Vector2 margin;
    private readonly Vector2 gridSize;
    private readonly List<CardIdentity> cards = new List<CardIdentity>();
    private Rect lastArea;
    private Rect lastViewport;

    public IReadOnlyList<CardIdentity> Cards => cards;

    public CardBoard(Transform parent, Camera camera, GameObject prefab, LevelData level,
        int levelNumber, float spacing, Vector2 margin)
    {
        this.camera = camera;
        this.margin = margin;
        root = new GameObject("Board").transform;
        root.SetParent(parent, false);

        int count = level.columns * level.rows;
        var deck = CardDeck.Deal(levelNumber, count / 2);
        float side = prefab.transform.Find("Front").GetComponent<SpriteRenderer>().sprite.bounds.size.x;
        // Preserve target width on tall boards where vertical space is limited.
        float heightRatio = level.rows > level.columns ? 1.02f : 1.18f;
        Vector2 pitch = new Vector2(side, side * heightRatio) + Vector2.one * spacing;
        gridSize = new Vector2(level.columns * pitch.x - spacing, level.rows * pitch.y - spacing);
        for (int i = 0; i < count; i++)
        {
            int row = i / level.columns;
            int col = i % level.columns;
            var card = Object.Instantiate(prefab, root).GetComponent<CardIdentity>();
            card.name = $"Card_{row}_{col}";
            card.transform.localPosition = new Vector3(
                (col - (level.columns - 1) * 0.5f) * pitch.x,
                ((level.rows - 1) * 0.5f - row) * pitch.y, 0f);
            card.Initialize(deck[i].icon, deck[i].rotation, heightRatio);
            card.FlipFaceDown();
            cards.Add(card);
        }
        Fit(Screen.safeArea);
    }

    public void Fit(Rect safeArea)
    {
        Rect viewport = camera.pixelRect;
        if (lastArea == safeArea && lastViewport == viewport) return;
        Rect visible = Rect.MinMaxRect(Mathf.Max(safeArea.xMin, viewport.xMin),
            Mathf.Max(safeArea.yMin, viewport.yMin), Mathf.Min(safeArea.xMax, viewport.xMax),
            Mathf.Min(safeArea.yMax, viewport.yMax));
        if (visible.width <= 0 || visible.height <= 0) return;

        lastArea = safeArea;
        lastViewport = viewport;
        float units = 2f * camera.orthographicSize / viewport.height;
        float width = visible.width * units * (1f - 2f * margin.x);
        float height = visible.height * units * (1f - 2f * margin.y);
        root.position = camera.ScreenToWorldPoint(new Vector3(visible.center.x,
            visible.center.y, -camera.transform.position.z));
        root.localScale = Vector3.one * Mathf.Min(width / gridSize.x, height / gridSize.y);
    }
}
