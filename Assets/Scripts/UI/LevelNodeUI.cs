using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button), typeof(Image))]
public sealed class LevelNodeUI : MonoBehaviour, ICanvasRaycastFilter
{
    [SerializeField] private TextMeshProUGUI levelLabel;
    [SerializeField] private Image[] stars;
    [SerializeField] private Sprite filledStar;
    [SerializeField] private Sprite emptyStar;

    private Action<int> onSelected;
    public int LevelNumber { get; private set; }

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(SelectLevel);
    }

    public void Bind(int levelNumber, int bestStars, bool unlocked, Action<int> selectLevel)
    {
        LevelNumber = levelNumber;
        levelLabel.text = levelNumber.ToString();
        onSelected = selectLevel;
        GetComponent<Button>().interactable = unlocked;

        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].sprite = i < bestStars ? filledStar : emptyStar;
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
