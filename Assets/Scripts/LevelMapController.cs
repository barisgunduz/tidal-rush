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
    [SerializeField] private Sprite retryIcon;
    [SerializeField] private Button settingsButton;
    [SerializeField] private RectTransform mapContent;
    [SerializeField] private LevelNodeUI levelNodePrefab;
    [SerializeField] private TMP_FontAsset journalFont;
    [SerializeField] private Texture2D miraPortrait;

    private Rect lastSafeArea;
    private Vector2Int lastScreenSize;
    private RectTransform[] nodes;
    private ScrollRect mapScroll;
    private bool leavingMap;
    private int selectedLevel;
    private VoyageBook book;

    private void Start()
    {
        FitSafeArea();
        SettingsGlyph.Attach(settingsButton.transform.Find("Icon").GetComponent<Image>());
        VoyageMotion.Enter(this, safeArea.gameObject);
        VoyageMotion.AddSea(safeArea);
        ProgressSummary progress = ProgressData.GetSummary();
        starCount.text = $"{progress.TotalStars}<color=#8B93A7> / {progress.MaxStars}</color>";
        mapScroll = mapContent.GetComponentInParent<ScrollRect>();
        int unlockedLevel = ProgressData.GetUnlockedLevel();
        int? retry = LevelSelection.ConsumeRetry();
        bool reveal = LevelSelection.ConsumeUnlock(unlockedLevel);
        float? scrollPosition = LevelSelection.MapScrollPosition;
        LevelSelection.Clear();
        selectedLevel = retry ?? unlockedLevel;
        if (retry.HasValue)
        {
            playButton.GetComponent<ButtonContent>().SetContent(retryIcon, "RETRY");
        }

        bool showMarker = retry.HasValue || ProgressData.GetBestStars(unlockedLevel) == 0;
        LevelRouteGraphic route = CreateLevelNodes(progress.LevelCount, unlockedLevel, showMarker);
        LighthouseEcho echo = null;
        if (unlockedLevel > 3)
        {
            echo = gameObject.AddComponent<LighthouseEcho>();
            echo.Bind(safeArea, nodes[2], playButton,
                backButton, journalFont, mapScroll, miraPortrait);
        }
        book = gameObject.AddComponent<VoyageBook>();
        book.Bind(safeArea, playButton, backButton, journalFont, mapScroll, echo, Launch);
        FocusLevel(selectedLevel);
        if (scrollPosition.HasValue)
            mapScroll.verticalNormalizedPosition = scrollPosition.Value;

        if (reveal)
        {
            VoyageAudio.Play(Cue.Unlock);
            route.Bind(nodes, unlockedLevel - 1);
            var node = nodes[unlockedLevel - 1].GetComponent<LevelNodeUI>();
            node.RevealUnlock(() => route.Reveal(unlockedLevel));
        }

        backButton.onClick.AddListener(() =>
        {
            if (leavingMap) return;
            leavingMap = true;
            SceneManager.LoadScene("MainMenu");
        });
        settingsButton.onClick.AddListener(() =>
        {
            if (leavingMap) return;
            leavingMap = true;
            LevelSelection.RememberMap(mapScroll.verticalNormalizedPosition, retry);
            SceneManager.LoadScene("Settings");
        });
        playButton.onClick.AddListener(() => PlayLevel(selectedLevel));
    }

    private LevelRouteGraphic CreateLevelNodes(int levelCount, int unlockedLevel, bool showMarker)
    {
        const float bottomPadding = 48f;
        const float topPadding = 64f;
        const float gap = 16f;
        float height = ((RectTransform)levelNodePrefab.transform).rect.height;
        float contentHeight = bottomPadding + topPadding + levelCount * height + (levelCount - 1) * gap;
        // The last marker needs headroom above the route. Other markers fit between bends.
        if (selectedLevel == levelCount && showMarker)
            contentHeight += 64f;
        mapContent.anchorMax = new Vector2(1f, 0f);
        mapContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentHeight);

        nodes = new RectTransform[levelCount];
        for (int level = 1; level <= levelCount; level++)
        {
            LevelNodeUI node = Instantiate(levelNodePrefab, mapContent);
            node.name = $"LevelNode_{level:00}";
            node.Bind(level, ProgressData.GetBestStars(level), unlockedLevel,
                showMarker && level == selectedLevel, PlayLevel);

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
        return route;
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

    private void PlayLevel(int level)
    {
        if (leavingMap) return;
        if (level == 1 && ProgressData.NeedsIntro)
        {
            mapScroll.StopMovement();
            gameObject.AddComponent<PlayGuide>().Show(safeArea, backButton, () => Launch(1, false));
            return;
        }
        if (!book.Choose(level)) Launch(level, false);
    }

    private void Launch(int level, bool practice)
    {
        if (leavingMap || !LevelSelection.TrySelect(level, practice)) return;

        leavingMap = true;
        SceneManager.LoadScene("MainGame");
    }

    private void Update()
    {
        if (Screen.safeArea != lastSafeArea || Screen.width != lastScreenSize.x ||
            Screen.height != lastScreenSize.y)
        {
            FitSafeArea();
            FocusLevel(selectedLevel);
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
