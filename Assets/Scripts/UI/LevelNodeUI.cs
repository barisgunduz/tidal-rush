using System;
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
    private Action<int> onSelected;
    public int LevelNumber { get; private set; }

    private void Awake()
    {
        unlockedRingColor = ring.color;
        unlockedLabelColor = levelLabel.color;
        GetComponent<Button>().onClick.AddListener(SelectLevel);
    }

    public void Bind(int levelNumber, int bestStars, int unlockedLevel, Action<int> selectLevel)
    {
        bool unlocked = levelNumber <= unlockedLevel;
        bool completed = levelNumber < unlockedLevel || (unlocked && bestStars > 0);
        bool current = unlocked && !completed;
        LevelNumber = levelNumber;
        levelLabel.text = levelNumber.ToString();
        onSelected = selectLevel;
        GetComponent<Button>().interactable = unlocked;
        lockIcon.SetActive(!unlocked);
        completionBadge.SetActive(completed);
        currentMarker.SetActive(current);
        nodeGlow.gameObject.SetActive(unlocked);
        Color glow = unlockedRingColor;
        glow.a = current ? 0.32f : 0.16f;
        nodeGlow.color = glow;
        ring.color = current ? unlockedLabelColor : unlocked ? unlockedRingColor : LockedColor;
        levelLabel.color = unlocked ? unlockedLabelColor : LockedColor;

        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].color = unlocked ? unlockedRingColor : LockedColor;
            stars[i].sprite = unlocked && i < bestStars ? filledStar : emptyStar;
        }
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
