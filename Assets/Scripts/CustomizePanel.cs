using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

/// <summary>
/// Customize screen ("Mooncatcher's wardrobe"): pick a container (jar, basket, tea glass…),
/// a hat, a sticker and the moonlight colour. Locked items cost moons from the moon bank.
/// Click an owned item to put it on; click a locked one to try it on, then press Unlock.
/// </summary>
public class CustomizePanel : MonoBehaviour
{
    private const string GiftKey = "WelcomeGift";
    private const int WelcomeGift = 30;

    [Header("Panel")]
    [SerializeField] private CanvasGroup root;
    [SerializeField] private RectTransform window;
    [SerializeField] private Button backButton;
    [SerializeField] private Button closeButton;

    [Header("Preview")]
    [SerializeField] private JarLook preview;
    [SerializeField] private RectTransform previewRoot;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI bankText;
    [SerializeField] private RectTransform bankPill;
    [SerializeField] private TextMeshProUGUI messageText;

    [Header("Tabs")]
    [SerializeField] private Button[] tabButtons;
    [SerializeField] private Image[] tabImages;
    [SerializeField] private Sprite tabActive;
    [SerializeField] private Sprite tabInactive;

    [Header("Grid")]
    [SerializeField] private CustomizeSlot[] slots;
    [SerializeField] private Sprite slotNormal;
    [SerializeField] private Sprite slotSelected;
    [SerializeField] private Sprite slotLocked;
    [SerializeField] private Sprite noneSprite;
    [SerializeField] private Sprite moonSprite;
    [SerializeField] private Image sparklePrefab;

    [Header("Unlock")]
    [SerializeField] private Button unlockButton;
    [SerializeField] private TextMeshProUGUI unlockLabel;

    private CustomizationCatalog.Category _tab;
    private int _tryOn = -1;
    private float _shownBank;
    private bool _open;

    public bool IsOpen => _open;
    private CustomizationCatalog Catalog => preview.Catalog;

    private void Awake()
    {
        if (PlayerPrefs.GetInt(GiftKey, 0) == 0)
        {
            PlayerPrefs.SetInt(GiftKey, 1);
            CustomizationSave.AddMoons(WelcomeGift);
            CustomizationSave.Save();
        }

        root.alpha = 0f;
        root.blocksRaycasts = false;
        root.interactable = false;

        backButton.onClick.AddListener(Close);
        closeButton.onClick.AddListener(Close);
        unlockButton.onClick.AddListener(Unlock);
        for (int i = 0; i < tabButtons.Length; i++)
        {
            int index = i;
            tabButtons[i].onClick.AddListener(() => SelectTab((CustomizationCatalog.Category)index, true));
        }
        for (int i = 0; i < slots.Length; i++)
        {
            int index = i;
            slots[i].button.onClick.AddListener(() => ClickSlot(index));
        }
        Localization.OnLanguageChanged += Refresh;
    }

    private void OnDestroy()
    {
        Localization.OnLanguageChanged -= Refresh;
        DOTween.Kill(this);
    }

    private void Update()
    {
        if (_open && Input.GetKeyDown(KeyCode.Escape)) Close();

        // Rainbow swatch keeps cycling.
        if (_open && _tab == CustomizationCatalog.Category.Glow)
        {
            CustomizationCatalog.Item[] items = Catalog.glows;
            for (int i = 0; i < slots.Length && i < items.Length; i++)
                if (items[i].id == "rainbow")
                    slots[i].icon.color = Color.HSVToRGB(Mathf.Repeat(Time.unscaledTime * 0.25f, 1f), 0.55f, 1f);
        }
    }

    // ------------------------------------------------------------------ open / close

    public void Open()
    {
        if (_open) return;
        _open = true;
        _tryOn = -1;
        _shownBank = CustomizationSave.Moons;
        bankText.text = _shownBank.ToString("N0");
        SelectTab(CustomizationCatalog.Category.Container, false);
        messageText.alpha = 0f;

        AudioManager.Play(AudioManager.Sfx.Whoosh, 0.8f);
        root.DOKill();
        window.DOKill();
        root.blocksRaycasts = true;
        root.interactable = true;

        Sequence s = DOTween.Sequence().SetTarget(this).SetUpdate(true);
        s.Append(root.DOFade(1f, 0.2f));
        window.localScale = new Vector3(0.4f, 0.4f, 1f);
        window.localRotation = Quaternion.Euler(0, 0, -8f);
        s.Join(window.DOScale(1f, 0.6f).SetEase(Ease.OutElastic, 1f, 0.55f));
        s.Join(window.DOLocalRotate(Vector3.zero, 0.45f).SetEase(Ease.OutBack));
        previewRoot.localScale = Vector3.zero;
        s.Insert(0.2f, previewRoot.DOScale(1f, 0.5f).SetEase(Ease.OutBack, 2f));
        for (int i = 0; i < slots.Length; i++)
        {
            Transform t = slots[i].transform;
            t.localScale = Vector3.zero;
            s.Insert(0.25f + i * 0.04f, t.DOScale(1f, 0.35f).SetEase(Ease.OutBack));
        }
    }

    public void Close()
    {
        if (!_open) return;
        _open = false;
        SettingsController.ClosedOnFrame = Time.frameCount;
        AudioManager.Play(AudioManager.Sfx.Whoosh, 0.6f, 0.1f);
        preview.ApplySaved();
        root.blocksRaycasts = false;
        root.interactable = false;
        window.DOKill();
        root.DOKill();
        window.DOScale(new Vector3(0.6f, 0.4f, 1f), 0.22f).SetEase(Ease.InBack).SetUpdate(true);
        root.DOFade(0f, 0.22f).SetUpdate(true);
    }

    // ------------------------------------------------------------------ tabs & slots

    private void SelectTab(CustomizationCatalog.Category tab, bool animate)
    {
        _tab = tab;
        _tryOn = -1;
        preview.ApplySaved();
        for (int i = 0; i < tabImages.Length; i++)
        {
            bool active = i == (int)tab;
            tabImages[i].sprite = active ? tabActive : tabInactive;
            var rt = tabImages[i].rectTransform;
            rt.DOKill();
            rt.DOAnchorPosY(active ? 8f : 0f, 0.2f).SetEase(Ease.OutBack).SetUpdate(true);
        }
        Refresh();
        if (!animate) return;
        AudioManager.Play(AudioManager.Sfx.Tick, 1f, 0.1f);
        for (int i = 0; i < slots.Length; i++)
        {
            Transform t = slots[i].transform;
            t.DOKill(true);
            t.localScale = Vector3.one * 0.6f;
            t.DOScale(1f, 0.3f).SetDelay(i * 0.025f).SetEase(Ease.OutBack).SetUpdate(true);
        }
    }

    private void Refresh()
    {
        CustomizationCatalog.Item[] items = Catalog.Get(_tab);
        int equipped = CustomizationSave.Equipped(_tab);
        for (int i = 0; i < slots.Length; i++)
        {
            CustomizeSlot slot = slots[i];
            bool used = i < items.Length;
            slot.gameObject.SetActive(used);
            if (!used) continue;

            CustomizationCatalog.Item item = items[i];
            bool owned = CustomizationSave.IsOwned(_tab, i);
            bool selected = _tryOn >= 0 ? i == _tryOn : i == equipped;
            slot.background.sprite = selected ? slotSelected : owned ? slotNormal : slotLocked;
            slot.check.enabled = owned && i == equipped;
            slot.lockGroup.SetActive(!owned);
            slot.costText.text = item.cost.ToString();

            if (_tab == CustomizationCatalog.Category.Glow)
            {
                slot.icon.sprite = moonSprite;
                slot.icon.color = item.color;
            }
            else
            {
                slot.icon.sprite = item.sprite != null ? item.sprite : noneSprite;
                slot.icon.color = item.sprite != null ? Color.white : new Color(1f, 1f, 1f, 0.45f);
            }
            if (!owned) slot.icon.color *= new Color(0.6f, 0.6f, 0.7f, 0.85f);
        }

        int shown = _tryOn >= 0 ? _tryOn : equipped;
        itemNameText.text = Localization.Get(items[Mathf.Clamp(shown, 0, items.Length - 1)].nameKey);

        bool canUnlock = _tryOn >= 0 && !CustomizationSave.IsOwned(_tab, _tryOn);
        unlockButton.gameObject.SetActive(canUnlock);
        var backRect = (RectTransform)backButton.transform;
        backRect.DOKill();
        backRect.DOAnchorPosX(canUnlock ? 200f : 0f, 0.25f).SetEase(Ease.OutBack).SetUpdate(true);
        if (canUnlock)
        {
            int cost = items[_tryOn].cost;
            unlockLabel.text = cost.ToString();
            // Price turns soft red when there are not enough moons yet.
            unlockLabel.color = CustomizationSave.Moons >= cost ? Color.white : new Color(1f, 0.62f, 0.58f);
        }
    }

    private void ClickSlot(int index)
    {
        CustomizationCatalog.Item[] items = Catalog.Get(_tab);
        if (index >= items.Length) return;

        if (CustomizationSave.IsOwned(_tab, index))
        {
            _tryOn = -1;
            CustomizationSave.Equip(_tab, index);
            preview.ApplySaved();
            preview.Bounce(_tab);
            AudioManager.Play(AudioManager.Sfx.Pop, 1f, 0.1f);
            Refresh();
            slots[index].check.rectTransform.DOKill(true);
            slots[index].check.rectTransform.DOPunchScale(Vector3.one * 0.6f, 0.35f, 8).SetUpdate(true);
            return;
        }

        // Try it on.
        _tryOn = index;
        TryOn(index);
        preview.Bounce(_tab);
        AudioManager.Play(AudioManager.Sfx.Tick, 1f, 0.1f);
        Refresh();
        RectTransform b = (RectTransform)unlockButton.transform;
        b.DOKill(true);
        b.localScale = Vector3.zero;
        b.DOScale(1f, 0.4f).SetEase(Ease.OutBack, 2f).SetUpdate(true);
    }

    private void TryOn(int index)
    {
        int c = CustomizationSave.Equipped(CustomizationCatalog.Category.Container);
        int h = CustomizationSave.Equipped(CustomizationCatalog.Category.Hat);
        int s = CustomizationSave.Equipped(CustomizationCatalog.Category.Sticker);
        int g = CustomizationSave.Equipped(CustomizationCatalog.Category.Glow);
        switch (_tab)
        {
            case CustomizationCatalog.Category.Container: c = index; break;
            case CustomizationCatalog.Category.Hat: h = index; break;
            case CustomizationCatalog.Category.Sticker: s = index; break;
            default: g = index; break;
        }
        preview.Apply(c, h, s, g);
    }

    private void Unlock()
    {
        if (_tryOn < 0) return;
        int index = _tryOn;
        CustomizationCatalog.Item item = Catalog.Get(_tab)[index];
        int before = CustomizationSave.Moons;

        if (!CustomizationSave.TryBuy(_tab, index, item.cost))
        {
            // Not enough moons: shake and tell the player how many are missing.
            AudioManager.Play(AudioManager.Sfx.Click, 1f, 0.3f);
            bankPill.DOKill(true);
            bankPill.DOShakeAnchorPos(0.45f, 18f, 30).SetUpdate(true);
            RectTransform b = (RectTransform)unlockButton.transform;
            b.DOKill(true);
            b.DOShakeAnchorPos(0.4f, 14f, 30).SetUpdate(true);
            ShowMessage(Localization.Format("need_moons", item.cost - before), new Color(1f, 0.5f, 0.45f));
            return;
        }

        // Unlocked: lock flies off, sparkles, chime, moon counter counts down.
        CustomizeSlot slot = slots[index];
        AudioManager.Play(AudioManager.Sfx.Chime, 1f, 0f);
        ShowMessage(Localization.Get("unlocked"), new Color(1f, 0.85f, 0.4f));
        Burst((RectTransform)slot.transform, 14);
        Burst(previewRoot, 18);
        DOVirtual.Float(before, CustomizationSave.Moons, 0.6f, v =>
        {
            _shownBank = v;
            bankText.text = Mathf.RoundToInt(v).ToString("N0");
        }).SetUpdate(true).SetTarget(this);
        bankPill.DOKill(true);
        bankPill.DOPunchScale(Vector3.one * 0.2f, 0.4f, 8).SetUpdate(true);

        _tryOn = -1;
        CustomizationSave.Equip(_tab, index);
        preview.ApplySaved();
        preview.Bounce(_tab);
        Refresh();
        var t = (RectTransform)slot.transform;
        t.DOKill(true);
        t.DOPunchScale(Vector3.one * 0.35f, 0.5f, 8).SetUpdate(true);
        t.DOPunchRotation(new Vector3(0, 0, 18f), 0.5f, 8).SetUpdate(true);
    }

    private void ShowMessage(string text, Color color)
    {
        messageText.DOKill();
        messageText.rectTransform.DOKill(true);
        messageText.text = text;
        messageText.color = color;
        messageText.alpha = 1f;
        messageText.rectTransform.DOPunchScale(Vector3.one * 0.3f, 0.35f, 8).SetUpdate(true);
        messageText.DOFade(0f, 0.4f).SetDelay(1.4f).SetUpdate(true);
    }

    private void Burst(RectTransform at, int count)
    {
        Vector2 centre = window.InverseTransformPoint(at.position);
        for (int i = 0; i < count; i++)
        {
            Image img = Instantiate(sparklePrefab, window);
            GameObject go = img.gameObject;
            RectTransform rt = img.rectTransform;
            rt.sizeDelta = Vector2.one * Random.Range(26f, 54f);
            rt.anchoredPosition = centre;
            img.color = Color.Lerp(new Color(1f, 0.85f, 0.4f), Color.white, Random.value);
            img.raycastTarget = false;
            float a = Random.Range(0f, Mathf.PI * 2f);
            Vector2 target = centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(90f, 220f);
            Sequence s = DOTween.Sequence().SetTarget(this).SetUpdate(true);
            s.Append(rt.DOAnchorPos(target, 0.6f).SetEase(Ease.OutCubic));
            s.Join(rt.DOLocalRotate(new Vector3(0, 0, Random.Range(-180f, 180f)), 0.6f));
            s.Join(img.DOFade(0f, 0.6f).SetEase(Ease.InQuad));
            s.SetLink(go);
            s.OnComplete(() => Destroy(go));
            s.OnKill(() => { if (go != null) Destroy(go); });
        }
    }
}
