using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject cardPrefab;

    [Header("Level Data")]
    public int currentLevel = 1;
    private VoyageStop stop;
    private bool practice, distinction;
    private CardIdentity marked;

    [Header("Grid")]
    [SerializeField] private float cellSpacing = 0.15f;
    [SerializeField, Range(0f, 0.3f)] private float horizontalMarginRatio = 0.08f;
    [SerializeField, Range(0f, 0.4f)] private float verticalMarginRatio = 0.1f;

    [Header("Camera")]
    [SerializeField] private float referenceAspectHeight = 16f;

    [Header("Match Rules")]
    [SerializeField] private float mismatchFlipBackDelay = 0.7f;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI movesText;
    [SerializeField] private TextMeshProUGUI matchesText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI startPrompt;
    [SerializeField] private bool rushEnabled = true;
    private readonly HashSet<(int, int)> assistedPairs = new();
    private int streak;
    private int bonuses;
    private RushWave rushWave;

    [Header("Win/Fail UI")]
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private TextMeshProUGUI winHeading;
    [SerializeField] private TextMeshProUGUI winSubtitle;
    [SerializeField] private TextMeshProUGUI starGoal;
    [SerializeField] private TextMeshProUGUI personalBest;
    [SerializeField] private TextMeshProUGUI levelCompleteTimeText;
    [SerializeField] private TextMeshProUGUI levelCompleteLevelText;
    [UnityEngine.Serialization.FormerlySerializedAs("levelCompleteMatchesText")]
    [SerializeField] private TextMeshProUGUI levelCompleteMovesText;
    [SerializeField] private Image levelCompleteStar1;
    [SerializeField] private Image levelCompleteStar2;
    [SerializeField] private Image levelCompleteStar3;
    [SerializeField] private Sprite starFilledSprite;
    [SerializeField] private Sprite starOutlineSprite;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button levelMapLink;
    [SerializeField] private GameObject levelFailedPanel;
    [SerializeField] private TextMeshProUGUI failedSubtitle;
    [SerializeField] private TextMeshProUGUI failedMatches;
    [SerializeField] private TextMeshProUGUI failedBest;
    [SerializeField] private TextMeshProUGUI failedMoves;
    [UnityEngine.Serialization.FormerlySerializedAs("retryButton")]
    [SerializeField] private Button failedMapButton;
    [SerializeField] private Button directRetryButton;
    [SerializeField] private Button backToMenuButton;
    // Full screen art backdrop shown behind the end panels, since the panels
    // themselves are small centered boxes, not full screen. Toggled with
    // them so the game grid isn't left showing through in between.
    [SerializeField] private GameObject endScreenBackground;
    // Container for the gameplay stat bar (Level/Time/Moves/Matches). Draw
    // order alone did not keep it behind the end panels (see BACKLOG.md
    // item 32), so it is explicitly hidden while an end panel is showing
    // and restored when gameplay resumes, instead of relying on sibling index.
    [SerializeField] private GameObject gameplayHud;

    [Header("Pause")]
    [SerializeField] private Button pauseButton;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseBackToMenuButton;
    [SerializeField] private Toggle pauseSfxToggle;
    [SerializeField] private Image pauseSfxToggleTrack;
    [SerializeField] private RectTransform pauseSfxToggleHandle;
    [SerializeField] private TextMeshProUGUI pauseSfxOnOffText;
    [SerializeField] private Toggle pauseMusicToggle;
    [SerializeField] private Image pauseMusicToggleTrack;
    [SerializeField] private RectTransform pauseMusicToggleHandle;
    [SerializeField] private TextMeshProUGUI pauseMusicOnOffText;

    [Header("Hint")]
    [SerializeField] private Button hintButton;
    [SerializeField] private Image hintFrameImage;
    [SerializeField] private Image hintIconImage;
    [SerializeField] private TextMeshProUGUI hintCountText;

    // Reveal duration and disabled-state dimming, not covered by BRAND.md's
    // Layout/Spacing tokens since those are spacing values, not timings or
    // opacity - kept local to this feature like mismatchFlipBackDelay above.
    private const float HintRevealDuration = 1.5f;
    private const float HintDisabledAlpha = 0.35f;

    private int hintsRemaining;

    // Toggle-on and toggle-off tinting, matching the Settings scene's own
    // SettingsController (BRAND.md: teal is calm/enabled, muted slate is
    // disabled). Duplicated here rather than shared, following this
    // project's existing per-class HexColor convention.
    private static readonly Color ToggleOnColor = HexColor("4FD1C5");
    private static readonly Color ToggleOffColor = HexColor("34435F");
    private static readonly Color OnOffTextOnColor = HexColor("4FD1C5");
    private static readonly Color OnOffTextOffColor = HexColor("8B93A7");

    // Same teal/muted-gray split as the toggle colors above: teal for an
    // earned star, BRAND.md's muted secondary-text gray for an unearned one.
    private static readonly Color StarEarnedColor = HexColor("4FD1C5");
    private static readonly Color StarUnearnedColor = HexColor("8B93A7");

    [Header("Timer")]
    [SerializeField] private float urgentThresholdSeconds = 5f;
    [SerializeField] private float pulseAmplitude = 0.08f;
    [SerializeField] private float pulseSpeed = 6f; // radians/second, gentle not jarring

    // Matches the approved gameplay mockup: teal is the normal countdown
    // color (BRAND.md's calm/progress color), orange still signals urgency.
    private static readonly Color NormalTimerColor = HexColor("4FD1C5");
    private static readonly Color UrgentTimerColor = HexColor("F6AD55");

    private CardBoard board;
    private readonly List<CardIdentity> flippedCards = new List<CardIdentity>(2);
    private bool inputLocked;
    private int pairCount;
    private int moveCount;
    private int matchCount;
    private int lastStarsEarned;

    private LevelData activeLevelData;

    private float timeRemaining;
    private Image leftTimeBar, rightTimeBar;
    private float elapsedSeconds;
    private int firstActionFrame;
    private bool timerRunning;
    private bool timerUrgent;
    private int displayedSeconds = -1;
    private bool reducedMotion;
    private bool newRecord;

    // True once either the win or the fail condition has fired for the
    // current round. Keeps the two mutually exclusive per level attempt.
    private bool roundEnded;
    private bool leavingRound;

    // True while the Pause panel is up. Distinct from inputLocked: inputLocked
    // covers the brief flip/match resolution window and must never pause the
    // timer, while isPaused is the explicit player pause and must freeze it.
    private bool isPaused;
    private float timeScaleBeforePause;

    public LevelData ActiveLevelData => activeLevelData;

    private void Start()
    {
        Random.InitState(System.Environment.TickCount);
        practice = LevelSelection.Practice;
        WireEndScreenButtons();
        SetupPauseToggles();
        if (practice) rushEnabled = false;
        currentLevel = LevelSelection.ConsumeOrContinue();
        stop = VoyageRoute.At(currentLevel);
        activeLevelData = LevelCatalog.Instance.GetLevel(currentLevel);
        StartRound();
    }

    // Debug hook: right-click the GameManager component header in the
    // Inspector to run this, or call it directly from any script/test code.
    // Settings calls ProgressData.ResetProgress() directly.
    [ContextMenu("Reset Progress (Testing)")]
    public void ResetProgressForTesting()
    {
        ProgressData.ResetProgress();
        Debug.Log("GameManager: progress reset to level 1.");
    }

    private void WireEndScreenButtons()
    {
        directRetryButton.onClick.AddListener(OnRetryClicked);
        if (continueButton != null)
        {
            continueButton.onClick.AddListener(practice ? OnRetryClicked : OnContinueClicked);
        }

        if (levelMapLink != null)
        {
            levelMapLink.onClick.AddListener(OnWinLinkClicked);
        }

        if (failedMapButton != null)
        {
            failedMapButton.onClick.AddListener(OnFailedMapClicked);
        }

        if (backToMenuButton != null)
        {
            backToMenuButton.onClick.AddListener(OnBackToMenuClicked);
        }

        if (pauseButton != null)
        {
            pauseButton.onClick.AddListener(OnPauseClicked);
        }

        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(OnResumeClicked);
        }

        if (pauseBackToMenuButton != null)
        {
            pauseBackToMenuButton.onClick.AddListener(OnBackToMenuClicked);
        }

        if (hintButton != null)
        {
            hintButton.onClick.AddListener(OnHintClicked);
        }
    }

    // Mirrors SettingsController's own toggle wiring exactly, so the Pause
    // panel's Sound Effects and Music rows read and persist through the
    // same SoundSettings statics the Settings scene uses.
    private void SetupPauseToggles()
    {
        SetupToggle(pauseSfxToggle, pauseSfxToggleTrack, pauseSfxToggleHandle, pauseSfxOnOffText,
            SoundSettings.IsSfxEnabled(), SoundSettings.SetSfxEnabled);

        SetupToggle(pauseMusicToggle, pauseMusicToggleTrack, pauseMusicToggleHandle, pauseMusicOnOffText,
            SoundSettings.IsMusicEnabled(), SoundSettings.SetMusicEnabled);
    }

    private void SetupToggle(Toggle toggle, Image track, RectTransform handle, TextMeshProUGUI onOffText, bool initialOn, System.Action<bool> persist)
    {
        if (toggle == null)
        {
            return;
        }

        toggle.SetIsOnWithoutNotify(initialOn);
        ApplyToggleVisual(track, handle, onOffText, initialOn);

        toggle.onValueChanged.AddListener(isOn =>
        {
            persist(isOn);
            ApplyToggleVisual(track, handle, onOffText, isOn);
        });
    }

    private void ApplyToggleVisual(Image track, RectTransform handle, TextMeshProUGUI onOffText, bool isOn)
    {
        if (track != null)
        {
            track.color = isOn ? ToggleOnColor : ToggleOffColor;
        }

        if (handle != null)
        {
            float trackHalfWidth = track != null ? track.rectTransform.rect.width / 2f : 50f;
            float handleRadius = handle.rect.width / 2f;
            const float padding = 6f;
            float throwX = trackHalfWidth - padding - handleRadius;
            handle.anchoredPosition = new Vector2(isOn ? throwX : -throwX, handle.anchoredPosition.y);
        }

        if (onOffText != null)
        {
            onOffText.text = isOn ? "ON" : "OFF";
            onOffText.color = isOn ? OnOffTextOnColor : OnOffTextOffColor;
        }
    }

    public void OnPauseClicked()
    {
        // Explicit guard: the pause button already lives under gameplayHud
        // (hidden during Level Complete/Failed), but this blocks any stray
        // trigger outright rather than relying on that alone.
        if (roundEnded || isPaused)
        {
            return;
        }

        isPaused = true;
        VoyageAudio.SetPaused(true);
        // Card animations and the hint and mismatch waits all use scaled time.
        timeScaleBeforePause = Time.timeScale;
        Time.timeScale = 0f;
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }

        // Same explicit hide mechanism as ShowLevelComplete/ShowLevelFailed
        // (BACKLOG.md item 32) - draw order alone lets the HUD bleed through
        // behind the panel. This also hides the pause button itself, since
        // it lives under gameplayHud.
        if (gameplayHud != null)
        {
            gameplayHud.SetActive(false);
        }
    }

    public void OnResumeClicked()
    {
        if (!isPaused)
        {
            return;
        }

        RestoreGameplayTime();
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        if (gameplayHud != null)
        {
            gameplayHud.SetActive(true);
        }
    }

    private void RestoreGameplayTime()
    {
        if (!isPaused) return;

        Time.timeScale = timeScaleBeforePause;
        isPaused = false;
        VoyageAudio.SetPaused(false);
    }

    private void OnDisable()
    {
        // Leaving a paused round must not freeze the next scene.
        RestoreGameplayTime();
    }

    private void OnApplicationPause(bool suspended)
    {
        if (suspended && (timerRunning || inputLocked || practice)) OnPauseClicked();
    }


    private void UpdateHintUI()
    {
        if (hintCountText != null)
        {
            hintCountText.text = hintsRemaining.ToString();
        }

        bool hasHints = hintsRemaining > 0;
        if (hintButton != null)
        {
            hintButton.interactable = hasHints;
        }

        float alpha = hasHints ? 1f : HintDisabledAlpha;
        SetImageAlpha(hintFrameImage, alpha);
        SetImageAlpha(hintIconImage, alpha);
        SetTextAlpha(hintCountText, alpha);
    }

    private static void SetImageAlpha(Image img, float alpha)
    {
        if (img == null)
        {
            return;
        }
        Color c = img.color;
        c.a = alpha;
        img.color = c;
    }

    private static void SetTextAlpha(TextMeshProUGUI txt, float alpha)
    {
        if (txt == null)
        {
            return;
        }
        Color c = txt.color;
        c.a = alpha;
        txt.color = c;
    }

    public void OnHintClicked()
    {
        if (roundEnded || isPaused || inputLocked || hintsRemaining <= 0)
        {
            return;
        }

        CardIdentity a, b;
        if (!TryFindRandomUnmatchedPair(out a, out b))
        {
            // Defensive no-op: hintsRemaining > 0 should always mean at
            // least one complete unmatched pair exists (pairs are only ever
            // matched together, never one card at a time), so this should
            // never trigger in practice.
            return;
        }

        StartClock();
        assistedPairs.Add((a.IconIndex, a.RotationDegrees));
        VoyageAudio.Play(Cue.Hint);
        streak = 0;
        UpdateRush();
        a.FlipFaceUp();
        b.FlipFaceUp();

        inputLocked = true;
        hintsRemaining--;
        UpdateHintUI();

        StartCoroutine(HintRevealRoutine(a, b));
    }

    private IEnumerator HintRevealRoutine(CardIdentity a, CardIdentity b)
    {
        yield return new WaitForSeconds(HintRevealDuration);

        a.FlipFaceDown();
        b.FlipFaceDown();
        inputLocked = false;
    }

    // Shuffles which face-down card is checked first so repeated hints on
    // the same board don't always surface the same pair, then does a plain
    // linear scan for its match - the board is small enough (max 21 pairs)
    // that this is simpler than a lookup table for a one-off pick.
    private bool TryFindRandomUnmatchedPair(out CardIdentity a, out CardIdentity b)
    {
        List<CardIdentity> faceDown = new List<CardIdentity>();
        foreach (CardIdentity card in board.Cards)
        {
            if (card.State == CardIdentity.CardState.FaceDown)
                faceDown.Add(card);
        }

        for (int i = faceDown.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            CardIdentity temp = faceDown[i];
            faceDown[i] = faceDown[j];
            faceDown[j] = temp;
        }

        for (int i = 0; i < faceDown.Count; i++)
        {
            for (int j = i + 1; j < faceDown.Count; j++)
            {
                if (faceDown[i].IconIndex == faceDown[j].IconIndex
                    && faceDown[i].RotationDegrees == faceDown[j].RotationDegrees)
                {
                    a = faceDown[i];
                    b = faceDown[j];
                    return true;
                }
            }
        }

        a = null;
        b = null;
        return false;
    }

    private void Update()
    {
        board.Fit(Screen.safeArea);
        // Runs unconditionally so the timer is never paused by the flip/match
        // resolution lock, and never affects that logic either.
        TickTimer();

        if (roundEnded)
        {
            return;
        }

        if (isPaused)
        {
            return;
        }

        if (inputLocked)
        {
            return;
        }

        if (!TryGetPointerDownPosition(out Vector2 screenPos))
        {
            return;
        }

        Camera cam = Camera.main;
        if (cam == null)
        {
            return;
        }

        Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        Collider2D hit = Physics2D.OverlapPoint(worldPos);
        if (hit == null)
        {
            return;
        }

        CardIdentity card = hit.GetComponent<CardIdentity>();
        if (card != null)
        {
            RequestFlip(card);
        }
    }

    private bool TryGetPointerDownPosition(out Vector2 screenPos)
    {
        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            screenPos = mouse.position.ReadValue();
            return true;
        }

        Touchscreen touch = Touchscreen.current;
        if (touch != null && touch.primaryTouch.press.wasPressedThisFrame)
        {
            screenPos = touch.primaryTouch.position.ReadValue();
            return true;
        }

        screenPos = default;
        return false;
    }

    // Entry point for a tap on a card. Called from Update()'s pointer/touch
    // detection, and safe to call directly (e.g. from tests or other input sources).
    public void RequestFlip(CardIdentity card)
    {
        if (roundEnded || inputLocked || isPaused || card == null)
        {
            return;
        }

        if (card.State != CardIdentity.CardState.FaceDown)
        {
            return;
        }

        StartClock();
        card.FlipFaceUp();
        VoyageAudio.Play(Cue.Flip);
        flippedCards.Add(card);

        if (flippedCards.Count < 2)
        {
            return;
        }

        CardIdentity first = flippedCards[0];
        CardIdentity second = flippedCards[1];
        flippedCards.Clear();

        // Count the attempt even when time expires during the mismatch delay.
        moveCount++;
        inputLocked = true;
        StartCoroutine(ResolvePair(first, second));
    }

    private IEnumerator ResolvePair(CardIdentity a, CardIdentity b)
    {
        bool isMatch = a.IconIndex == b.IconIndex && a.RotationDegrees == b.RotationDegrees;

        if (isMatch)
        {
            a.SetMatched();
            b.SetMatched();
            matchCount++;
            if (matchCount == 1 && marked != null && (a == marked || b == marked))
                distinction = true;
            Cue feedback = Cue.Match;
            if (matchCount < pairCount && rushEnabled && bonuses < 2 &&
                !assistedPairs.Contains((a.IconIndex, a.RotationDegrees)))
            {
                streak++;
                if (streak == 3)
                {
                    streak = 0;
                    bonuses++;
                    if (stop.Chain) distinction = true;
                    timeRemaining += 2f;
                    UpdateTimerDisplay();
                    SetTimerUrgent(timeRemaining <= urgentThresholdSeconds);
                    rushWave.Play();
                    feedback = Cue.Rush;
                }
                UpdateRush();
                if (feedback == Cue.Rush && ProgressData.TakeTip(ProgressData.FirstRush))
                    startPrompt.text = "Three clean pairs earned 2s";
            }
            UpdateUI();
            if (matchCount < pairCount) VoyageAudio.Play(feedback);
        }
        else
        {
            a.ShowMiss();
            b.ShowMiss();
            UpdateUI();
            streak = 0;
            UpdateRush();
            if (!practice && ProgressData.TakeTip(ProgressData.FirstMiss))
                startPrompt.text = "Miss. Cards stay in the same spots.";
            VoyageAudio.Play(Cue.Miss);
            yield return new WaitForSeconds(mismatchFlipBackDelay);
            a.FlipFaceDown();
            b.FlipFaceDown();
        }

        inputLocked = false;

        if (isMatch && matchCount >= pairCount)
        {
            OnAllPairsMatched();
        }
    }

    private void UpdateUI()
    {
        if (movesText != null)
        {
            movesText.text = moveCount.ToString();
        }

        if (matchesText != null)
        {
            // TMP parses rich text tags by default, tinting the live match
            // count teal to match the approved gameplay mockup's stat row.
            matchesText.text = "<color=#4FD1C5>" + matchCount + "</color> / " + pairCount;
        }
    }

    private void UpdateLevelText()
    {
        if (levelText != null)
        {
            levelText.text = currentLevel.ToString();
        }
    }

    private void ResetTimer()
    {
        if (!practice)
        {
            leftTimeBar = CreateTimeBar("DividerLineLeft", 1);
            rightTimeBar = CreateTimeBar("DividerLineRight", 0);
        }
        timeRemaining = activeLevelData.timeLimitSeconds;
        elapsedSeconds = 0f;
        timerRunning = false;
        startPrompt.text = practice ? "Practice only. No records." : stop.Prompt;
        startPrompt.gameObject.SetActive(true);
        timerUrgent = false;

        if (timerText != null)
        {
            timerText.color = NormalTimerColor;
            timerText.transform.localScale = Vector3.one;
        }

        UpdateTimerDisplay();
    }

    private Image CreateTimeBar(string divider, float origin)
    {
        var track = gameplayHud.transform.Find(divider).GetComponent<Image>();
        track.color = new Color32(139, 147, 167, 100);
        var bar = new GameObject("Time remaining", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        bar.gameObject.layer = track.gameObject.layer;
        bar.raycastTarget = false;
        var rect = bar.rectTransform;
        rect.SetParent(track.transform, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(origin, 0.5f);
        rect.sizeDelta = new Vector2(track.rectTransform.rect.width, 5);
        return bar;
    }

    private void StartClock()
    {
        if (timerRunning) return;
        if (practice) return;
        firstActionFrame = Time.frameCount;
        timerRunning = true;
        startPrompt.gameObject.SetActive(rushEnabled);
        if (rushEnabled)
        {
            rushWave = new GameObject("RushWave", typeof(RectTransform), typeof(RushWave)).GetComponent<RushWave>();
            rushWave.rectTransform.SetParent(startPrompt.transform, false);
            rushWave.raycastTarget = false;
            rushWave.color = NormalTimerColor;
            UpdateRush();
        }
    }

    private void UpdateRush()
    {
        if (!rushEnabled || practice) return;
        startPrompt.color = NormalTimerColor;
        startPrompt.text = bonuses == 2 ? "RUSH   +4s   MAX" :
            $"RUSH   {streak} / 3    Three clean pairs for +2s";
    }

    private void TickTimer()
    {
        // Hint clicks can arrive before Update. Exclude time before the first input.
        if (!timerRunning || isPaused || Time.frameCount == firstActionFrame) return;

        elapsedSeconds += Time.deltaTime;
        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            timerRunning = false;
            UpdateTimerDisplay();
            if (timerText != null)
            {
                timerText.transform.localScale = Vector3.one;
            }
            Debug.Log("GameManager: level timer reached zero.");
            OnTimerExpired();
            return;
        }

        if (timeRemaining <= urgentThresholdSeconds && displayedSeconds != Mathf.CeilToInt(timeRemaining))
            VoyageAudio.Play(Cue.Tick);
        SetTimerUrgent(timeRemaining <= urgentThresholdSeconds);
        UpdateTimerDisplay();

        if (timerUrgent && !reducedMotion && timerText != null)
        {
            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmplitude;
            timerText.transform.localScale = Vector3.one * pulse;
        }
    }

    private void SetTimerUrgent(bool urgent)
    {
        if (timerUrgent == urgent)
        {
            return;
        }

        timerUrgent = urgent;
        displayedSeconds = -1;
        UpdateTimerDisplay();

        if (timerText != null)
        {
            timerText.color = urgent ? UrgentTimerColor : NormalTimerColor;
            if (!urgent)
            {
                timerText.transform.localScale = Vector3.one;
            }
        }
    }

    private void UpdateTimerDisplay()
    {
        if (timerText == null)
        {
            return;
        }

        if (practice)
        {
            timerText.text = "FREE";
            return;
        }
        int seconds = Mathf.CeilToInt(timeRemaining);
        if (seconds == displayedSeconds) return;
        displayedSeconds = seconds;
        float remaining = Mathf.Clamp01(seconds / activeLevelData.timeLimitSeconds);
        leftTimeBar.rectTransform.localScale = rightTimeBar.rectTransform.localScale =
            new Vector3(remaining, 1, 1);
        leftTimeBar.color = rightTimeBar.color = timerUrgent ? UrgentTimerColor : NormalTimerColor;
        string clock = $"<mspace=0.66em>{FormatMinutesSeconds(timeRemaining)}</mspace>";
        timerText.text = timerUrgent ? $"!  {clock}  !" : clock;
    }

    private static Color HexColor(string hex)
    {
        Color c;
        ColorUtility.TryParseHtmlString("#" + hex, out c);
        return c;
    }

    private void OnAllPairsMatched()
    {
        if (roundEnded)
        {
            return;
        }

        roundEnded = true;
        timerRunning = false;

        if (practice)
        {
            ShowLevelComplete();
            return;
        }

        int previous = ProgressData.GetUnlockedLevel();

        int moveTarget = RoundRules.MoveTarget(pairCount);
        int timeTarget = RoundRules.TimeTarget(activeLevelData.timeLimitSeconds);
        lastStarsEarned = RoundRules.CalculateStarRating(moveCount, elapsedSeconds, moveTarget, timeTarget);
        float previousTime = ProgressData.GetBestTimeSeconds(currentLevel);
        int previousMoves = ProgressData.GetBestMoves(currentLevel);
        ProgressData.SetUnlockedLevelIfHigher(currentLevel + 1);
        ProgressData.SetBestStarsIfHigher(currentLevel, lastStarsEarned);
        ProgressData.SetBestTimeIfFaster(currentLevel, elapsedSeconds);
        ProgressData.SetBestMovesIfLower(currentLevel, moveCount);
        int unlocked = ProgressData.GetUnlockedLevel();
        if (unlocked > previous) LevelSelection.ReturnAfterUnlock(unlocked);
        if (stop.Goal == Objective.Clean && assistedPairs.Count == 0) distinction = true;
        if (distinction) ProgressData.Mark(currentLevel, ProgressData.Distinction);
        ShowRecords(previousTime, previousMoves, moveTarget, timeTarget);

        VoyageAudio.Play(Cue.Win);
        ShowLevelComplete();
    }

    private void ShowRecords(float previousTime, int previousMoves, int moveTarget, int timeTarget)
    {
        float bestTime = ProgressData.GetBestTimeSeconds(currentLevel);
        int bestMoves = ProgressData.GetBestMoves(currentLevel);
        bool faster = previousTime > 0f && bestTime < previousTime;
        bool fewer = previousMoves > 0 && bestMoves < previousMoves;
        newRecord = faster || fewer;
        if (newRecord) personalBest.color = StarEarnedColor;
        string label = faster || fewer ? "New best" : "Best";
        personalBest.text = $"{label}  {FormatFinishTime(bestTime)}  ·  {bestMoves} moves";
        starGoal.text = lastStarsEarned switch
        {
            1 => $"2 stars: finish in {moveTarget} moves or fewer",
            2 => $"3 stars: {moveTarget} moves or fewer in {timeTarget}s",
            _ => "All three stars earned"
        };
    }

    // A run just over the star threshold must not appear to meet it.
    private static string FormatFinishTime(float seconds)
    {
        return $"{Mathf.Ceil(seconds * 100f) / 100f:0.00}s";
    }

    private void OnTimerExpired()
    {
        if (roundEnded)
        {
            return;
        }

        roundEnded = true;
        // Cancel pending hint and mismatch waits before they can update the failed round.
        StopAllCoroutines();
        VoyageAudio.Play(Cue.Loss);
        ShowLevelFailed();
    }

    private void ShowLevelComplete()
    {
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
            VoyageMotion.Enter(this, levelCompletePanel);
            if (newRecord) StartCoroutine(VoyageMotion.Accent(personalBest.transform, 0.32f));
        }

        if (levelCompleteLevelText != null)
        {
            levelCompleteLevelText.text = currentLevel.ToString();
        }

        if (levelCompleteMovesText != null)
        {
            levelCompleteMovesText.text = moveCount.ToString();
        }

        if (practice)
        {
            ShowPracticeResults();
        }
        else
        {
            ShowRankedResults();
        }

        if (endScreenBackground != null)
        {
            endScreenBackground.SetActive(true);
        }

        if (gameplayHud != null)
        {
            gameplayHud.SetActive(false);
        }
    }

    private void ShowPracticeResults()
    {
        winHeading.text = "PRACTICE";
        int misses = moveCount - matchCount;
        winSubtitle.text = misses switch
        {
            0 => "Every move was a match",
            1 => "All pairs found with one miss",
            _ => $"All pairs found with {misses} misses"
        };
        levelCompleteStar1.transform.parent.gameObject.SetActive(false);
        var stats = (RectTransform)levelCompleteTimeText.transform.parent;
        stats.Find("TimeRemainingLabel").GetComponent<TextMeshProUGUI>().text = "PAIRS MATCHED";
        levelCompleteTimeText.text = $"{matchCount} / {pairCount}";
        stats.anchoredPosition = Vector2.down * 8;
        starGoal.text = "Practice does not save stars or records";
        starGoal.rectTransform.anchoredPosition = Vector2.down * 196;
        personalBest.gameObject.SetActive(false);

        var replay = continueButton.GetComponent<ButtonContent>();
        replay.SetContent(directRetryButton.GetComponent<ButtonContent>().Icon.sprite, "TRY AGAIN");
        replay.GetComponent<RectTransform>().anchoredPosition = Vector2.down * 344;
        levelMapLink.GetComponent<RectTransform>().anchoredPosition = Vector2.down * 492;
    }

    private void ShowRankedResults()
    {
        if (levelCompleteTimeText != null)
            levelCompleteTimeText.text = FormatFinishTime(elapsedSeconds);
        UpdateLevelCompleteStars();

        if (currentLevel == LevelCatalog.Instance.Count)
        {
            ProgressSummary summary = ProgressData.GetSummary();
            winHeading.text = "GAME";
            winSubtitle.text = $"All home    {summary.TotalStars} / {summary.MaxStars} stars";
            continueButton.GetComponent<ButtonContent>().Label.text = "LEVEL MAP";
            levelMapLink.GetComponentInChildren<TextMeshProUGUI>().text = "MAIN MENU";
        }
        else if (stop.Ending != null || distinction)
        {
            winSubtitle.text = stop.Ending ?? "Bonus goal complete";
        }
    }

    private void UpdateLevelCompleteStars()
    {
        SetStarIcon(levelCompleteStar1, 1);
        SetStarIcon(levelCompleteStar2, 2);
        SetStarIcon(levelCompleteStar3, 3);
    }

    private void SetStarIcon(Image starImage, int starPosition)
    {
        if (starImage == null)
        {
            return;
        }

        bool earned = starPosition <= lastStarsEarned;
        starImage.sprite = earned ? starFilledSprite : starOutlineSprite;
        starImage.color = earned ? StarEarnedColor : StarUnearnedColor;
        if (earned) StartCoroutine(VoyageMotion.Accent(starImage.transform, starPosition * 0.08f));
    }

    private void ShowLevelFailed()
    {
        if (levelFailedPanel != null)
        {
            levelFailedPanel.SetActive(true);
            VoyageMotion.Enter(this, levelFailedPanel);
            StartCoroutine(VoyageMotion.Accent(failedMatches.transform, 0.08f));
        }

        int best = ProgressData.RecordMatches(currentLevel, matchCount);
        int left = pairCount - matchCount;
        failedSubtitle.text = $"Level {currentLevel} · {left} {(left == 1 ? "pair" : "pairs")} left";
        failedMatches.text = $"<color=#F6AD55>{matchCount}</color> / {pairCount}";
        failedBest.text = best.ToString();
        failedMoves.text = moveCount.ToString();

        if (endScreenBackground != null)
        {
            endScreenBackground.SetActive(true);
        }

        if (gameplayHud != null)
        {
            gameplayHud.SetActive(false);
        }
    }

    // Shared with the gameplay countdown's mm:ss format so end panel time
    // values read consistently with the timer players just watched.
    private static string FormatMinutesSeconds(float seconds)
    {
        int displaySeconds = Mathf.CeilToInt(seconds);
        int minutes = displaySeconds / 60;
        int secs = displaySeconds % 60;
        return string.Format("{0:00}:{1:00}", minutes, secs);
    }

    private void HideEndPanels()
    {
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false);
        }

        if (levelFailedPanel != null)
        {
            levelFailedPanel.SetActive(false);
        }

        if (endScreenBackground != null)
        {
            endScreenBackground.SetActive(false);
        }

        if (gameplayHud != null)
        {
            gameplayHud.SetActive(true);
        }
    }

    public void OnContinueClicked()
    {
        LeaveRound("LevelMap");
    }

    private void OnWinLinkClicked()
    {
        if (!practice && currentLevel == LevelCatalog.Instance.Count)
            OnBackToMenuClicked();
        else
            OnContinueClicked();
    }

    private void OnFailedMapClicked()
    {
        LeaveRound("LevelMap", retry: true);
    }

    private void OnRetryClicked()
    {
        if (leavingRound || !roundEnded || !LevelSelection.TrySelect(currentLevel, practice)) return;
        LeaveRound("MainGame");
    }

    public void OnBackToMenuClicked()
    {
        LeaveRound("MainMenu");
    }

    private void LeaveRound(string destination, bool retry = false)
    {
        if (leavingRound) return;

        leavingRound = true;
        if (retry) LevelSelection.ReturnAfterLoss(currentLevel);
        SceneManager.LoadScene(destination);
    }

    private IEnumerator PreviewDeal()
    {
        inputLocked = true;
        hintButton.interactable = false;
        // Highlight one actual pair before revealing the rest of a search board.
        marked = stop.Marked ? board.Cards[Random.Range(0, board.Cards.Count)] : null;
        if (marked != null)
        {
            foreach (var card in board.Cards)
                if (card.IconIndex == marked.IconIndex && card.RotationDegrees == marked.RotationDegrees)
                    card.FlipFaceUp();
            yield return new WaitForSeconds(1.8f);
        }
        if (stop.Preview)
        {
            foreach (var card in board.Cards) card.FlipFaceUp();
            yield return new WaitForSeconds(2.4f);
        }
        foreach (var card in board.Cards) card.FlipFaceDown();
        yield return new WaitForSeconds(0.26f);
        inputLocked = false;
        UpdateHintUI();
        startPrompt.text = practice ? "Practice only. No records." :
            stop.Marked ? "Find the lit pair first" :
            stop.Step < 360 ? "Match the symbol and its direction" : "Tap a card to start";
    }

    private void StartRound()
    {
        reducedMotion = VoyageMotion.Reduced;
        pausePanel.GetComponent<Image>().color = HexColor("0F1420");
        VoyageMotion.AddSea(pausePanel.transform);
        VoyageMotion.Enter(this, gameplayHud);
        VoyageMotion.AddSea(gameplayHud.transform);
        VoyageMotion.AddSea(endScreenBackground.transform);
        Camera cam = Camera.main;
        cam.orthographic = true;
        cam.orthographicSize = referenceAspectHeight / 2f;
        if (practice && currentLevel % 5 == 1)
        {
            activeLevelData = Instantiate(activeLevelData);
            activeLevelData.rows = 2;
            activeLevelData.columns = 4;
        }
        pairCount = activeLevelData.columns * activeLevelData.rows / 2;
        board = new CardBoard(transform, cam, cardPrefab, activeLevelData, currentLevel,
            cellSpacing, new Vector2(horizontalMarginRatio, verticalMarginRatio));

        if (practice && currentLevel % 5 == 1)
        {
            Destroy(activeLevelData);
            activeLevelData = LevelCatalog.Instance.GetLevel(currentLevel);
        }
        pausePanel.SetActive(false);
        hintsRemaining = RoundRules.GetHintAllowanceForLevel(currentLevel);
        UpdateHintUI();
        HideEndPanels();
        ResetTimer();
        UpdateLevelText();
        UpdateUI();
        if (stop.Preview || stop.Marked) StartCoroutine(PreviewDeal());
    }

}
