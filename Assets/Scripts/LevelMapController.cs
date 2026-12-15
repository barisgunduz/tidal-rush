using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class LevelMapController : MonoBehaviour
{
    [SerializeField] private RectTransform safeArea;
    [SerializeField] private TextMeshProUGUI starCount;
    [SerializeField] private Button backButton;
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;

    private Rect lastSafeArea;
    private Vector2Int lastScreenSize;

    private void Start()
    {
        FitSafeArea();
        ProgressSummary progress = ProgressData.GetSummary();
        starCount.text = $"{progress.TotalStars}<color=#8B93A7> / {progress.MaxStars}</color>";

        backButton.onClick.AddListener(() => SceneManager.LoadScene("MainMenu"));
        settingsButton.onClick.AddListener(() => SceneManager.LoadScene("Settings"));
        playButton.onClick.AddListener(PlayLevel);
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
