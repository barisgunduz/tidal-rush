using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button), typeof(Image))]
public sealed class LevelNodeUI : MonoBehaviour, ICanvasRaycastFilter
{
    [SerializeField] private TextMeshProUGUI levelLabel;
    [SerializeField] private Image ring;
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private GameObject completionBadge;
    [SerializeField] private Image nodeGlow;
    [SerializeField] private GameObject currentMarker;
    [SerializeField] private Image[] stars;
    [SerializeField] private Sprite filledStar;
    [SerializeField] private Sprite emptyStar;

    private static readonly Color LockedColor = new Color32(139, 147, 167, 255);
    private Color unlockedRingColor;
    private Color unlockedLabelColor;
    private Image currentRing;
    private Action<int> onSelected;
    public int LevelNumber { get; private set; }

    private void Awake()
    {
        unlockedRingColor = ring.color;
        unlockedLabelColor = levelLabel.color;
        LayoutContents();
        GetComponent<Button>().onClick.AddListener(SelectLevel);
    }

    private void LayoutContents()
    {
        // Keep the 136-unit touch circle fixed while positioning the badges on its rim.
        var padlock = (RectTransform)lockIcon.transform;
        padlock.sizeDelta = new Vector2(48, 48);
        padlock.anchoredPosition = Vector2.up * 8;
        ((RectTransform)completionBadge.transform).sizeDelta = new Vector2(42, 42);

        levelLabel.fontSize = 54;
        levelLabel.rectTransform.sizeDelta = new Vector2(110, 80);
        levelLabel.rectTransform.anchoredPosition = Vector2.up * 10;
        foreach (Image star in stars)
            star.rectTransform.sizeDelta = new Vector2(24, 24);
    }

    public void Bind(int levelNumber, int bestStars, int unlockedLevel, bool current, Action<int> selectLevel)
    {
        bool unlocked = levelNumber <= unlockedLevel;
        bool completed = levelNumber < unlockedLevel || (unlocked && bestStars > 0);
        LevelNumber = levelNumber;
        levelLabel.text = levelNumber.ToString();
        onSelected = selectLevel;
        GetComponent<Button>().interactable = unlocked;
        lockIcon.SetActive(!unlocked);
        completionBadge.SetActive(completed);
        currentMarker.SetActive(current);
        if (current && !currentRing)
        {
            currentRing = Instantiate(ring, ring.transform.parent);
            currentRing.name = "CurrentRing";
            currentRing.transform.SetSiblingIndex(ring.transform.GetSiblingIndex());
            currentRing.rectTransform.sizeDelta = Vector2.one * 181;
            currentRing.color = unlockedRingColor;
            currentRing.raycastTarget = false;
        }
        if (currentRing) currentRing.gameObject.SetActive(current);
        nodeGlow.gameObject.SetActive(unlocked);
        nodeGlow.rectTransform.sizeDelta = Vector2.one * (current ? 260 : 224);
        Color glow = unlockedRingColor;
        glow.a = current ? 0.38f : 0.16f;
        nodeGlow.color = glow;
        ring.color = current ? unlockedLabelColor : unlocked ? unlockedRingColor : LockedColor;
        levelLabel.color = unlocked ? unlockedLabelColor : LockedColor;

        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].color = unlocked ? unlockedRingColor : LockedColor;
            stars[i].sprite = unlocked && i < bestStars ? filledStar : emptyStar;
        }
    }

    public void RevealUnlock(Action lightPath)
    {
        if (VoyageMotion.Reduced)
        {
            lightPath();
            return;
        }
        StartCoroutine(AnimateUnlock(lightPath));
    }

    private IEnumerator AnimateUnlock(Action lightPath)
    {
        // Only the presentation changes. The new board is already playable.
        Bind(LevelNumber, 0, LevelNumber - 1, false, onSelected);
        GetComponent<Button>().interactable = true;
        Vector3 lockScale = lockIcon.transform.localScale;
        const float shrinkDuration = 0.18f;
        for (float t = 0; t < shrinkDuration; t += Time.unscaledDeltaTime)
        {
            lockIcon.transform.localScale = lockScale * Mathf.SmoothStep(1f, 0f, t / shrinkDuration);
            yield return null;
        }

        lockIcon.transform.localScale = lockScale;
        Bind(LevelNumber, 0, LevelNumber, true, onSelected);
        lightPath();
        Vector3 scale = ring.transform.localScale;
        const float pulseDuration = 0.2f;
        for (float t = 0; t < pulseDuration; t += Time.unscaledDeltaTime)
        {
            ring.transform.localScale = scale * (1f + 0.09f * Mathf.Sin(Mathf.PI * t / pulseDuration));
            yield return null;
        }
        ring.transform.localScale = scale;
    }

    private void SelectLevel()
    {
        onSelected?.Invoke(LevelNumber);
    }

    // Keep the transparent corners outside the circular touch target.
    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        var rect = (RectTransform)transform;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rect, screenPoint, eventCamera, out Vector2 point))
        {
            return false;
        }

        float radius = Mathf.Min(rect.rect.width, rect.rect.height) * 0.5f;
        return (point - rect.rect.center).sqrMagnitude <= radius * radius;
    }
}
