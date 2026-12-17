using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

/// <summary>
/// Dresses a jar with the equipped container, hat, sticker and moonlight colour.
/// Used by the jar in the game and by the preview in the Customize screen.
/// The "rainbow" moonlight slowly cycles through every colour.
/// </summary>
public class JarLook : MonoBehaviour
{
    [SerializeField] private CustomizationCatalog catalog;
    [SerializeField] private RectTransform jarRect;
    [SerializeField] private Image containerImage;
    [SerializeField] private Image fillImage;
    [SerializeField] private Image glowImage;
    [SerializeField] private Image hatImage;
    [SerializeField] private Image stickerImage;
    [SerializeField] private bool followSave = true;

    private bool _rainbow;
    private Color _glowColor = new Color(1f, 0.85f, 0.4f);

    public CustomizationCatalog Catalog => catalog;
    public Color GlowColor => _glowColor;

    private void Start()
    {
        if (followSave) ApplySaved();
        CustomizationSave.OnChanged += OnSaveChanged;
    }

    private void OnDestroy()
    {
        CustomizationSave.OnChanged -= OnSaveChanged;
        if (hatImage != null) hatImage.rectTransform.DOKill();
        if (stickerImage != null) stickerImage.rectTransform.DOKill();
    }

    private void OnSaveChanged()
    {
        if (followSave) ApplySaved();
    }

    public void ApplySaved()
    {
        Apply(CustomizationSave.Equipped(CustomizationCatalog.Category.Container),
              CustomizationSave.Equipped(CustomizationCatalog.Category.Hat),
              CustomizationSave.Equipped(CustomizationCatalog.Category.Sticker),
              CustomizationSave.Equipped(CustomizationCatalog.Category.Glow));
    }

    public void Apply(int container, int hat, int sticker, int glow)
    {
        CustomizationCatalog.Item c = Pick(catalog.containers, container);
        CustomizationCatalog.Item h = Pick(catalog.hats, hat);
        CustomizationCatalog.Item s = Pick(catalog.stickers, sticker);
        CustomizationCatalog.Item g = Pick(catalog.glows, glow);

        containerImage.sprite = c.sprite;
        fillImage.sprite = c.fillSprite;

        Vector2 size = jarRect.rect.size;
        hatImage.enabled = h.sprite != null;
        if (hatImage.enabled)
        {
            hatImage.sprite = h.sprite;
            var hr = hatImage.rectTransform;
            hr.anchorMin = hr.anchorMax = new Vector2(0.5f, c.hatY);
            hr.pivot = new Vector2(0.5f, 0.12f);
            hr.anchoredPosition = Vector2.zero;
            float w = size.x * c.hatSize * h.hatSize;
            hr.sizeDelta = new Vector2(w, w * 0.75f);
        }

        stickerImage.enabled = s.sprite != null;
        if (stickerImage.enabled)
        {
            stickerImage.sprite = s.sprite;
            var sr = stickerImage.rectTransform;
            sr.anchorMin = sr.anchorMax = c.stickerPos;
            sr.anchoredPosition = Vector2.zero;
            sr.sizeDelta = Vector2.one * size.x * c.stickerSize;
        }

        _rainbow = g.id == "rainbow";
        _glowColor = g.color;
        ApplyGlowColour(_glowColor);
    }

    private void ApplyGlowColour(Color col)
    {
        fillImage.color = new Color(col.r, col.g, col.b, fillImage.color.a > 0f ? fillImage.color.a : 0.9f);
        if (glowImage != null) glowImage.color = new Color(col.r, col.g, col.b, glowImage.color.a);
    }

    private void Update()
    {
        if (!_rainbow) return;
        _glowColor = Color.HSVToRGB(Mathf.Repeat(Time.unscaledTime * 0.25f, 1f), 0.55f, 1f);
        ApplyGlowColour(_glowColor);
    }

    /// <summary>Little celebration when something new is put on.</summary>
    public void Bounce(CustomizationCatalog.Category category)
    {
        RectTransform target = category switch
        {
            CustomizationCatalog.Category.Hat => hatImage.rectTransform,
            CustomizationCatalog.Category.Sticker => stickerImage.rectTransform,
            _ => jarRect
        };
        target.DOKill(true);
        if (category == CustomizationCatalog.Category.Hat)
        {
            Vector2 p = target.anchoredPosition;
            target.anchoredPosition = p + new Vector2(0f, 180f);
            target.DOAnchorPos(p, 0.5f).SetEase(Ease.OutBounce).SetUpdate(true);
        }
        else if (category == CustomizationCatalog.Category.Sticker)
        {
            target.localScale = Vector3.one * 2.2f;
            target.localRotation = Quaternion.Euler(0, 0, -30f);
            target.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetUpdate(true);
            target.DOLocalRotate(Vector3.zero, 0.35f).SetEase(Ease.OutBack).SetUpdate(true);
        }
        else
        {
            target.DOPunchScale(new Vector3(0.25f, -0.2f, 0f), 0.45f, 7, 0.6f).SetUpdate(true);
        }
    }

    private static CustomizationCatalog.Item Pick(CustomizationCatalog.Item[] items, int index) =>
        items[Mathf.Clamp(index, 0, items.Length - 1)];
}
