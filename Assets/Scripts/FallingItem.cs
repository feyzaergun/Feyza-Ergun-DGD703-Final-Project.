using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

/// <summary>
/// Something that falls from the night sky. Moved by MooncatcherGame every frame;
/// ghosts and bats swing from side to side while they fall.
/// </summary>
public class FallingItem : MonoBehaviour
{
    public enum Kind { Moon, Star, Skull, Ghost, Bat, Potion, Heart, Answer }

    [SerializeField] private Image icon;
    [SerializeField] private Image glow;
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private Image trailPrefab;

    public Kind Type { get; private set; }
    public RectTransform Rect { get; private set; }
    public float Radius { get; private set; }
    public int Value { get; private set; }

    public bool IsHazard => Type == Kind.Skull || Type == Kind.Ghost;
    public bool IsGood => Type == Kind.Moon || Type == Kind.Star || Type == Kind.Potion || Type == Kind.Heart;

    private float _speed;
    private float _baseX;
    private float _swayAmplitude;
    private float _swayFrequency;
    private float _spin;
    private float _age;
    private float _trailTimer;

    public void Setup(Kind type, Sprite sprite, Color glowColor, float size, float x, float y, float speed, float swayAmplitude, float swayFrequency)
    {
        Rect = (RectTransform)transform;
        Type = type;
        icon.sprite = sprite;
        Rect.sizeDelta = Vector2.one * size;
        Radius = size * 0.42f;
        glow.color = glowColor;
        glow.enabled = glowColor.a > 0f;
        if (label != null) label.gameObject.SetActive(false);
        icon.color = Color.white;

        _baseX = x;
        _speed = speed;
        _swayAmplitude = swayAmplitude;
        _swayFrequency = swayFrequency;
        _spin = type == Kind.Star ? Random.Range(-220f, 220f) : Random.Range(-25f, 25f);
        Rect.anchoredPosition = new Vector2(x, y);

        // Pop in so nothing appears out of thin air.
        Rect.localScale = Vector3.zero;
        Rect.DOScale(1f, 0.35f).SetEase(Ease.OutBack);
        if (glow.enabled)
            glow.rectTransform.DOScale(1.25f, 0.6f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    /// <summary>Turns the item into a math answer bubble showing a number.</summary>
    public void SetAnswer(int value)
    {
        Value = value;
        _spin = 0f;
        label.gameObject.SetActive(true);
        label.text = value.ToString();
        icon.rectTransform.DOScale(1.08f, 0.4f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    /// <summary>Moves the item; returns its new position.</summary>
    public Vector2 Tick(float deltaTime, float minX, float maxX)
    {
        _age += deltaTime;
        Vector2 p = Rect.anchoredPosition;
        p.y -= _speed * deltaTime;
        p.x = Mathf.Clamp(_baseX + Mathf.Sin(_age * _swayFrequency * Mathf.PI * 2f) * _swayAmplitude, minX, maxX);
        Rect.anchoredPosition = p;

        if (Type == Kind.Ghost || Type == Kind.Bat)
            icon.rectTransform.localScale = new Vector3(Mathf.Cos(_age * _swayFrequency * Mathf.PI * 2f) >= 0f ? 1f : -1f, 1f, 1f);
        else
            icon.rectTransform.Rotate(0f, 0f, _spin * deltaTime);

        // Moons and stars leave a fading trail of after-images.
        if (Type == Kind.Moon || Type == Kind.Star)
        {
            _trailTimer -= deltaTime;
            if (_trailTimer <= 0f)
            {
                _trailTimer = 0.05f;
                SpawnAfterImage();
            }
        }

        return p;
    }

    public void Despawn(bool caught)
    {
        Rect.DOKill();
        glow.rectTransform.DOKill();
        icon.rectTransform.DOKill();
        if (!caught)
        {
            Destroy(gameObject);
            return;
        }
        // Get sucked into the jar.
        Rect.DOScale(0f, 0.18f).SetEase(Ease.InBack).SetUpdate(true).OnComplete(() => Destroy(gameObject));
    }

    private void SpawnAfterImage()
    {
        Image img = Instantiate(trailPrefab, Rect.parent);
        GameObject go = img.gameObject;
        RectTransform rt = img.rectTransform;
        rt.SetSiblingIndex(Rect.GetSiblingIndex());
        rt.anchoredPosition = Rect.anchoredPosition;
        rt.sizeDelta = Rect.sizeDelta * 0.8f;
        rt.localRotation = icon.rectTransform.localRotation;
        img.sprite = icon.sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;
        img.color = new Color(1f, 0.9f, 0.6f, 0.35f);
        rt.DOScale(0.3f, 0.3f).SetEase(Ease.InQuad).SetLink(go);
        img.DOFade(0f, 0.3f).SetLink(go).OnComplete(() => Destroy(go));
    }

    private void OnDestroy()
    {
        transform.DOKill();
        if (icon != null) icon.rectTransform.DOKill();
        if (glow != null) glow.rectTransform.DOKill();
    }
}
