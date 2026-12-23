using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Continue / Play")]
    [SerializeField] private Button continueButton;
    [SerializeField] private TextMeshProUGUI continueButtonLabel;

    [Header("Settings")]
    [SerializeField] private Button settingsButton;

    [Header("Quit")]
    [SerializeField] private Button quitButton;
    [SerializeField] private GameObject quitConfirmPanel;
    [SerializeField] private Button quitConfirmYesButton;
    [SerializeField] private Button quitConfirmNoButton;

    private void Start()
    {
        if (continueButton != null)
        {
            continueButton.onClick.AddListener(OnContinueClicked);
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OnSettingsClicked);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(OnQuitClicked);
        }

        if (quitConfirmYesButton != null)
        {
            quitConfirmYesButton.onClick.AddListener(OnQuitConfirmed);
        }

        if (quitConfirmNoButton != null)
        {
            quitConfirmNoButton.onClick.AddListener(OnQuitCancelled);
        }

        HideQuitConfirm();
        ConfirmationDialog.Bind(quitConfirmPanel, quitButton, quitConfirmYesButton, quitConfirmNoButton);
        UpdateContinueLabel();
        Transform menu = continueButton.transform.parent;
        SettingsGlyph.Attach(settingsButton.transform.Find("Icon").GetComponent<Image>());
        VoyageMotion.Enter(this, menu.gameObject);
        var logo = (RectTransform)menu.Find("WaveLogo");
        logo.sizeDelta = new Vector2(272, 272);
        logo.anchoredPosition = Vector2.up * 552;
        var canvas = continueButton.GetComponentInParent<Canvas>().rootCanvas;
        MenuHarbor.Attach(canvas.transform.Find("Background").GetComponent<Image>(), logo);
        foreach (string title in new[] { "TitleTIDAL", "TitleRUSH" })
        {
            var word = menu.Find(title).GetComponent<TextMeshProUGUI>();
            word.fontStyle |= FontStyles.Italic;
            word.fontSize = 120;
            word.rectTransform.anchoredPosition += Vector2.down * 32;
        }
        continueButton.GetComponent<RectTransform>().anchoredPosition = Vector2.down * 216;
        settingsButton.GetComponent<RectTransform>().anchoredPosition = Vector2.down * 347;
        quitButton.GetComponent<RectTransform>().anchoredPosition = Vector2.down * 478;
        var summary = ProgressData.GetSummary();
        var progress = Instantiate(continueButtonLabel, menu);
        progress.name = "VoyageProgress";
        progress.fontSize = 32;
        progress.color = new Color32(232, 236, 244, 255);
        progress.alignment = TextAlignmentOptions.Center;
        progress.raycastTarget = false;
        progress.rectTransform.sizeDelta = new Vector2(828, 64);
        progress.rectTransform.anchoredPosition = Vector2.down * 48;
        progress.text = summary.CompletedLevels == 0 ? "Match pairs before time runs out" :
            $"<color=#4FD1C5>{summary.CompletedLevels}</color> / {summary.LevelCount} levels     <color=#4FD1C5>{summary.TotalStars}</color> / {summary.MaxStars} stars";
    }

    // Fresh install has no saved progress beyond level 1, so the button
    // reads "PLAY" then. Any progress past level 1 switches it to "CONTINUE".
    // Uppercase to match the mockup's bold uppercase button typography.
    private void UpdateContinueLabel()
    {
        if (continueButtonLabel == null)
        {
            return;
        }

        bool hasProgress = ProgressData.GetUnlockedLevel() > 1;
        continueButtonLabel.text = hasProgress ? "CONTINUE" : "PLAY";
    }

    public void OnContinueClicked()
    {
        LevelSelection.Clear();
        SceneManager.LoadScene("LevelMap");
    }

    public void OnSettingsClicked()
    {
        SceneManager.LoadScene("Settings");
    }

    public void OnQuitClicked()
    {
        if (quitConfirmPanel != null)
        {
            quitConfirmPanel.SetActive(true);
        }
    }

    private void OnQuitConfirmed()
    {
        Debug.Log("MainMenuController: Quit confirmed, calling Application.Quit().");
        Application.Quit();
    }

    private void OnQuitCancelled()
    {
        HideQuitConfirm();
    }

    private void HideQuitConfirm()
    {
        if (quitConfirmPanel != null)
        {
            quitConfirmPanel.SetActive(false);
        }
    }
}
