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
    private AspectRatioFitter lighthouse;

    private void Start()
    {
        lighthouse = transform.Find("Lighthouse").GetComponent<AspectRatioFitter>();
        lighthouse.enabled = false;
        FitSafeArea();
        ProgressSummary progress = ProgressData.GetSummary();
        ConfigureHeader(progress);
        VoyageMotion.Enter(this, safeArea.gameObject);
        mapScroll = mapContent.GetComponentInParent<ScrollRect>();
        int unlockedLevel = ProgressData.GetUnlockedLevel();
        int? retry = LevelSelection.ConsumeRetry();
        bool reveal = LevelSelection.ConsumeUnlock(unlockedLevel);
        float? scrollPosition = LevelSelection.MapScrollPosition;
        LevelSelection.Clear();
        selectedLevel = retry ?? unlockedLevel;
        ConfigureNavigation(retry.HasValue);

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

    private void ConfigureNavigation(bool retry)
    {
        var back = backButton.GetComponent<ButtonContent>();
        var play = playButton.GetComponent<ButtonContent>();
        if (retry) play.SetContent(retryIcon, "RETRY");

        // Journal controls clone this button and replace its text over a solid fill.
        // Keep the light ink local to the map's transparent frame.
        play.Label.text = $"<color=#E8ECF4>{play.Label.text} {selectedLevel}</color>";
        play.Label.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 166);
        play.Label.fontSize = retry && selectedLevel >= 10 ? 30 : 32;
        back.Label.fontSize = 38;
        LayoutNavigationButton(back, Vector2.left);
        LayoutNavigationButton(play, Vector2.right);
    }

    private static void LayoutNavigationButton(ButtonContent content, Vector2 iconSide)
    {
        // The arrow, triangle and retry sprites include transparent padding.
        content.Label.rectTransform.anchoredPosition = -iconSide * 26;
        content.Icon.rectTransform.sizeDelta = new Vector2(56, 56);
        content.Icon.rectTransform.anchoredPosition = iconSide * (content.Label.preferredWidth * 0.5f + 12);
    }

    private void ConfigureHeader(ProgressSummary progress)
    {
        var header = safeArea.Find("Header");
        var anchor = (RectTransform)header.Find("Anchor");
        anchor.sizeDelta = new Vector2(64, 64);
        var wordmark = header.Find("Wordmark").GetComponent<TextMeshProUGUI>();
        wordmark.fontSize = 50;
        SettingsGlyph.Attach(settingsButton.transform.Find("Icon").GetComponent<Image>());

        // Center the star and label together for both single and double digit totals.
        var star = (RectTransform)starCount.transform.parent.Find("Star");
        starCount.fontSize = 36;
        starCount.text = $"{progress.TotalStars}<color=#8B93A7> / {progress.MaxStars}</color>";
        const float gap = 10;
        star.anchoredPosition = Vector2.left * ((starCount.preferredWidth + gap) * 0.5f);
        starCount.rectTransform.anchoredPosition = Vector2.right * ((star.rect.width + gap) * 0.5f);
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

        // Frame the shared artwork around the lens at its SS7 position.
        // Coordinates are measured from the lower left of each image.
        Vector2 lens = new Vector2(821f / 941, 1 - 448f / 1672);
        Vector2 target = new Vector2(858f / 941, 1 - 288f / 1672);
        Rect viewport = GetComponent<Canvas>().worldCamera.pixelRect;
        float relativeWidth = lighthouse.aspectRatio * viewport.height / viewport.width;
        float height = Mathf.Max(target.y / lens.y, target.x / (lens.x * relativeWidth));
        Vector2 size = new Vector2(height * relativeWidth, height);
        var background = (RectTransform)lighthouse.transform;
        background.anchorMin = target - Vector2.Scale(lens, size);
        background.anchorMax = background.anchorMin + size;
        background.offsetMin = background.offsetMax = Vector2.zero;
    }
}
