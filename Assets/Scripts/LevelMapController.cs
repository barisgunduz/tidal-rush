using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class LevelMapController : MonoBehaviour
{
    // Horizontal centers along one repeating bend, relative to the map width.
    private static readonly float[] RouteAnchors = { 0.25f, 0.41f, 0.63f, 0.27f, 0.44f, 0.63f, 0.41f };

    [SerializeField] private RectTransform safeArea;
    [SerializeField] private TextMeshProUGUI starCount;
    [SerializeField] private Button backButton;
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private RectTransform mapContent;
    [SerializeField] private LevelNodeUI levelNodePrefab;

    private Rect lastSafeArea;
    private Vector2Int lastScreenSize;
    private RectTransform[] nodes;
    private ScrollRect mapScroll;

    private void Start()
    {
        FitSafeArea();
        ProgressSummary progress = ProgressData.GetSummary();
        starCount.text = $"{progress.TotalStars}<color=#8B93A7> / {progress.MaxStars}</color>";
        mapScroll = mapContent.GetComponentInParent<ScrollRect>();
        int unlockedLevel = ProgressData.GetUnlockedLevel();
        CreateLevelNodes(progress.LevelCount, unlockedLevel);
        FocusLevel(unlockedLevel);

        backButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));
        settingsButton.onClick.AddListener(() => SceneManager.LoadScene("Settings"));
        playButton.onClick.AddListener(PlayLevel);
    }

    private void CreateLevelNodes(int levelCount, int unlockedLevel)
    {
        const float bottomPadding = 48f;
        const float topPadding = 64f;
        const float gap = 16f;
        float height = ((RectTransform)levelNodePrefab.transform).rect.height;
        float contentHeight = bottomPadding + topPadding + levelCount * height + (levelCount - 1) * gap;
        // The last marker needs headroom above the route. Other markers fit between bends.
        if (unlockedLevel == levelCount && ProgressData.GetBestStars(unlockedLevel) == 0)
            contentHeight += 64f;
        mapContent.anchorMax = new Vector2(1f, 0f);
        mapContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentHeight);

        nodes = new RectTransform[levelCount];
        for (int level = 1; level <= levelCount; level++)
        {
            LevelNodeUI node = Instantiate(levelNodePrefab, mapContent);
            node.name = $"LevelNode_{level:00}";
            node.Bind(level, ProgressData.GetBestStars(level), unlockedLevel, null);

            RectTransform rect = (RectTransform)node.transform;
            int index = level - 1;
            float x = RouteAnchors[index % RouteAnchors.Length];
            rect.anchorMin = rect.anchorMax = new Vector2(x, 0f);
            float y = bottomPadding + height * 0.5f + index * (height + gap);
            rect.anchoredPosition = Vector2.up * y;
            nodes[index] = rect;
        }

        var route = new GameObject("Route", typeof(RectTransform), typeof(LevelRouteGraphic))
            .GetComponent<LevelRouteGraphic>();
        route.gameObject.layer = mapContent.gameObject.layer;
        route.raycastTarget = false;
        RectTransform path = route.rectTransform;
        path.SetParent(mapContent, false);
        path.SetAsFirstSibling();
        path.pivot = mapContent.pivot;
        path.anchorMin = Vector2.zero;
        path.anchorMax = Vector2.one;
        path.sizeDelta = Vector2.zero;
        path.anchoredPosition = Vector2.zero;
        route.Bind(nodes, unlockedLevel);
    }

    private void FocusLevel(int level)
    {
        Canvas.ForceUpdateCanvases();
        float viewportHeight = mapScroll.viewport.rect.height;
        float travel = mapContent.rect.height - viewportHeight;
        float offset = nodes[level - 1].anchoredPosition.y - viewportHeight * 0.5f;
        mapScroll.StopMovement();
        mapScroll.verticalNormalizedPosition = travel > 0f ? Mathf.Clamp01(offset / travel) : 0f;
    }

    private void PlayLevel()
    {
        if (LevelSelection.TrySelect(ProgressData.GetUnlockedLevel()))
        {
            SceneManager.LoadScene("MainGame");
        }
    }

    private void Update()
    {
        if (Screen.safeArea != lastSafeArea || Screen.width != lastScreenSize.x ||
            Screen.height != lastScreenSize.y)
        {
            FitSafeArea();
            FocusLevel(ProgressData.GetUnlockedLevel());
        }
    }

    private void FitSafeArea()
    {
        if (Screen.width <= 0 || Screen.height <= 0)
        {
            return;
        }

        lastSafeArea = Screen.safeArea;
        lastScreenSize = new Vector2Int(Screen.width, Screen.height);
        safeArea.anchorMin = lastSafeArea.min / (Vector2)lastScreenSize;
        safeArea.anchorMax = lastSafeArea.max / (Vector2)lastScreenSize;
    }
}
