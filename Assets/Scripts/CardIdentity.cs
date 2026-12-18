using System.Collections;
using UnityEngine;

public class CardIdentity : MonoBehaviour
{
    public enum CardState
    {
        FaceDown,
        FaceUp,
        Matched
    }

    // A pair's identity is (icon, rotation angle) - two cards only match if
    // both the icon and the rotation are the same.
    public int IconIndex;
    public int RotationDegrees;
    public CardState State { get; private set; } = CardState.FaceDown;

    // Real nautical icon sprites, index 0-7. Same order as BRAND.md's symbol
    // list: Anchor, Compass, Wave, Sailboat, Shell, Map, Dolphin, Lightning.
    [SerializeField] private Sprite[] iconSprites;

    // BRAND.md: symbols are "simple, single color line or flat icons" - all
    // icons render in one fixed color. Pairs are told apart by real icon
    // shape and rotation now, not by a per-pair tint (that was only needed
    // while every card used the same placeholder triangle).
    // Deep navy, sampled from the approved mockup (SS3) to read against the
    // flipped card's cream background - was off-white for the old dark card.
    private static readonly Color IconColor = HexColor("102640");

    private static readonly Color Teal = HexColor("4FD1C5");
    private static readonly Color Slate = HexColor("8B93A7");
    private Transform art;
    private GameObject front, back;
    private SpriteRenderer symbol, edge;
    private Transform shortStroke, longStroke;
    private bool missed;
    private bool reduced;

    private void Awake()
    {
        // Only artwork turns. The root collider stays full width during rapid taps.
        reduced = VoyageMotion.Reduced;
        front = transform.Find("Front").gameObject;
        back = transform.Find("Back").gameObject;
        art = new GameObject("Artwork").transform;
        art.SetParent(transform, false);
        front.transform.SetParent(art, false);
        back.transform.SetParent(art, false);
        symbol = back.transform.Find("Symbol").GetComponent<SpriteRenderer>();
        symbol.transform.localScale *= 0.84f;
        var pattern = front.transform.Find("Pattern").GetComponent<SpriteRenderer>();
        int design = ProgressData.EquippedBack;
        var style = CardBacks.Designs[design];
        pattern.sprite = CardBacks.Instance.Emblem(design);
        pattern.color = style.Ink;
        pattern.transform.localScale *= 0.78f;

        var face = front.GetComponent<SpriteRenderer>();
        face.color = style.Paper;
        edge = Layer("Edge", face, -1);
        edge.transform.localScale = Vector3.one * 1.035f;
        float side = face.sprite.bounds.size.x;
        shortStroke = Layer("Short stroke", face, 2).transform;
        longStroke = Layer("Long stroke", face, 2).transform;
        shortStroke.localScale = new Vector3(0.064f, 0.024f, 1);
        longStroke.localScale = new Vector3(0.116f, 0.024f, 1);
        shortStroke.localPosition = new Vector3(0.30f, 0.32f) * side;
        longStroke.localPosition = new Vector3(0.36f, 0.34f) * side;
        shortStroke.localRotation = Quaternion.Euler(0, 0, -45);
    }

    private SpriteRenderer Layer(string label, SpriteRenderer face, int order)
    {
        var layer = new GameObject(label).AddComponent<SpriteRenderer>();
        layer.transform.SetParent(art, false);
        layer.sprite = face.sprite;
        layer.sharedMaterial = face.sharedMaterial;
        layer.sortingLayerID = face.sortingLayerID;
        layer.sortingOrder = order;
        layer.color = IconColor;
        return layer;
    }

    public void ApplyIcon(int iconIndex, int rotationDegrees)
    {
        IconIndex = iconIndex;
        RotationDegrees = rotationDegrees;
        symbol.sprite = iconSprites[iconIndex];
        symbol.color = IconColor;
        symbol.transform.localRotation = Quaternion.Euler(0, 0, rotationDegrees);
    }

    public void FlipFaceUp() => Turn(CardState.FaceUp);
    public void FlipFaceDown() => Turn(CardState.FaceDown);

    public void SetMatched()
    {
        State = CardState.Matched;
        Mark(false);
        if (!reduced) StartCoroutine(Confirm());
    }

    public void ShowMiss() => Mark(true);

    private void Mark(bool miss)
    {
        missed = miss;
        edge.color = miss ? HexColor("E8ECF4") : Teal;
        longStroke.localRotation = Quaternion.Euler(0, 0, miss ? -45 : 45);
        ShowMarks(back.activeSelf);
    }

    private void ShowMarks(bool visible)
    {
        shortStroke.gameObject.SetActive(visible && State == CardState.Matched);
        longStroke.gameObject.SetActive(visible && (missed || State == CardState.Matched));
    }

    private void Turn(CardState state)
    {
        StopAllCoroutines();
        State = state;
        missed = false;
        ShowMarks(false);
        bool reveal = state == CardState.FaceUp;
        edge.color = reveal ? Teal : Color.Lerp(HexColor("263352"), Slate, 0.48f);
        if (reduced || !isActiveAndEnabled || back.activeSelf == reveal)
        {
            art.localScale = Vector3.one;
            ShowSide(reveal);
            return;
        }
        StartCoroutine(Flip(reveal));
    }

    private void ShowSide(bool reveal)
    {
        front.SetActive(!reveal);
        back.SetActive(reveal);
        ShowMarks(reveal);
    }

    private IEnumerator Flip(bool reveal)
    {
        bool switched = false;
        for (float t = 0; t < 0.24f; t += Time.deltaTime)
        {
            if (!switched && t >= 0.12f)
            {
                ShowSide(reveal);
                switched = true;
            }
            art.localScale = new Vector3(Mathf.Abs(Mathf.Cos(Mathf.PI * t / 0.24f)), 1, 1);
            yield return null;
        }
        ShowSide(reveal);
        art.localScale = Vector3.one;
    }

    private IEnumerator Confirm()
    {
        // Pulse the rim independently of an in-flight flip.
        for (float t = 0; t < 0.18f; t += Time.deltaTime)
        {
            float pulse = Mathf.Sin(Mathf.PI * t / 0.18f);
            edge.transform.localScale = Vector3.one * (1.035f + 0.058f * pulse);
            yield return null;
        }
        edge.transform.localScale = Vector3.one * 1.035f;
    }

    private static Color HexColor(string hex)
    {
        Color c;
        ColorUtility.TryParseHtmlString("#" + hex, out c);
        return c;
    }
}
