using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

/// <summary>
/// Settings panel: music and SFX volume, music on/off, screen shake, quality and language.
/// Opens with a dimmed backdrop, an elastic pop and rows that slide in one by one;
/// closes faster with a squash. ESC or Back closes it. Everything is saved in PlayerPrefs.
/// </summary>
public class SettingsController : MonoBehaviour
{
    private const string ScreenShakeKey = "ScreenShake";

    /// <summary>True when the player wants the screen to shake on hits (on by default).</summary>
    public static bool ScreenShake => PlayerPrefs.GetInt(ScreenShakeKey, 1) == 1;
    private const string QualityKey = "QualityIndex";

    [Header("Window")]
    [SerializeField] private CanvasGroup settingsCanvasGroup;
    [SerializeField] private RectTransform settingsWindow;
    [SerializeField] private CanvasGroup[] rows;

    [Header("Controls")]
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private TextMeshProUGUI musicVolumeValue;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private TextMeshProUGUI sfxVolumeValue;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Toggle screenShakeToggle;
    [SerializeField] private QualitySelector qualitySelector;
    [SerializeField] private Button backButton;
    [SerializeField] private Button closeButton;

    [Header("Labels that pop when their control changes")]
    [SerializeField] private RectTransform musicVolumeLabel;
    [SerializeField] private RectTransform sfxVolumeLabel;
    [SerializeField] private RectTransform musicToggleLabel;
    [SerializeField] private RectTransform screenShakeLabel;
    [SerializeField] private RectTransform qualityLabel;

    private bool _isOpen;
    private bool _initialised;
    private float _lastTickTime;

    public bool IsOpen => _isOpen;

    /// <summary>Frame on which the panel last closed, so ESC is not handled twice (e.g. by the pause menu).</summary>
    public static int ClosedOnFrame { get; set; } = -1;

    private void Start()
    {
        Initialise();
        settingsCanvasGroup.alpha = 0f;
        settingsCanvasGroup.blocksRaycasts = false;
        settingsCanvasGroup.interactable = false;
        settingsWindow.localScale = Vector3.zero;
    }

    private void Initialise()
    {
        if (_initialised) return;
        _initialised = true;

        AudioManager audio = AudioManager.Instance;
        float musicVol = audio != null ? audio.MusicVolume : PlayerPrefs.GetFloat(AudioManager.MusicVolumeKey, 0.7f);
        float sfxVol = audio != null ? audio.SfxVolume : PlayerPrefs.GetFloat(AudioManager.SfxVolumeKey, 0.8f);
        bool musicOn = audio != null ? audio.MusicOn : PlayerPrefs.GetInt(AudioManager.MusicOnKey, 1) == 1;
        bool shake = ScreenShake;
        int quality = PlayerPrefs.GetInt(QualityKey, 2);

        musicVolumeSlider.SetValueWithoutNotify(musicVol);
        sfxVolumeSlider.SetValueWithoutNotify(sfxVol);
        musicToggle.SetIsOnWithoutNotify(musicOn);
        screenShakeToggle.SetIsOnWithoutNotify(shake);
        qualitySelector.SetIndexWithoutNotify(quality);
        UpdateValueTexts();
        ApplyQuality(quality);

        musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxVolumeSlider.onValueChanged.AddListener(SetSfxVolume);
        musicToggle.onValueChanged.AddListener(SetMusic);
        screenShakeToggle.onValueChanged.AddListener(SetScreenShake);
        qualitySelector.OnIndexChanged += SetQuality;
        backButton.onClick.AddListener(CloseSettings);
        if (closeButton != null) closeButton.onClick.AddListener(CloseSettings);
    }

    private void Update()
    {
        if (_isOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            AudioManager.Play(AudioManager.Sfx.Click);
            CloseSettings();
        }
    }

    public void OpenSettings()
    {
        Initialise();
        _isOpen = true;
        gameObject.SetActive(true);
        AudioManager.Play(AudioManager.Sfx.Whoosh, 0.8f);

        settingsCanvasGroup.DOKill();
        settingsCanvasGroup.blocksRaycasts = true;
        settingsCanvasGroup.interactable = true;
        settingsCanvasGroup.DOFade(1f, 0.25f).SetUpdate(true);

        settingsWindow.DOKill();
        settingsWindow.localScale = new Vector3(0.6f, 0.4f, 1f);
        settingsWindow.localRotation = Quaternion.Euler(0f, 0f, -4f);
        settingsWindow.DOScale(1f, 0.55f).SetEase(Ease.OutElastic, 1f, 0.5f).SetUpdate(true);
        settingsWindow.DOLocalRotate(Vector3.zero, 0.45f).SetEase(Ease.OutBack).SetUpdate(true);

        for (int i = 0; i < rows.Length; i++)
        {
            CanvasGroup row = rows[i];
            RectTransform rt = (RectTransform)row.transform;
            row.DOKill();
            rt.DOKill(true);
            row.alpha = 0f;
            float delay = 0.12f + i * 0.06f;
            row.DOFade(1f, 0.25f).SetDelay(delay).SetUpdate(true);
            rt.DOAnchorPosX(120f, 0.4f).From(true).SetDelay(delay).SetEase(Ease.OutBack).SetUpdate(true);
        }
    }

    public void CloseSettings()
    {
        if (!_isOpen) return;
        _isOpen = false;
        ClosedOnFrame = Time.frameCount;
        PlayerPrefs.Save();

        settingsCanvasGroup.interactable = false;
        settingsCanvasGroup.blocksRaycasts = false;

        settingsWindow.DOKill();
        settingsWindow.DOScale(new Vector3(0.7f, 0.5f, 1f), 0.2f).SetEase(Ease.InBack).SetUpdate(true);
        settingsCanvasGroup.DOKill();
        settingsCanvasGroup.DOFade(0f, 0.2f).SetUpdate(true);
    }

    private void SetMusicVolume(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(value);
        else PlayerPrefs.SetFloat(AudioManager.MusicVolumeKey, value);
        UpdateValueTexts();
        Tick(musicVolumeLabel);
    }

    private void SetSfxVolume(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetSfxVolume(value);
        else PlayerPrefs.SetFloat(AudioManager.SfxVolumeKey, value);
        UpdateValueTexts();
        Tick(sfxVolumeLabel);
    }

    private void SetMusic(bool isOn)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicOn(isOn);
        else PlayerPrefs.SetInt(AudioManager.MusicOnKey, isOn ? 1 : 0);
        AudioManager.Play(AudioManager.Sfx.Pop);
        Punch(musicToggleLabel);
        Punch((RectTransform)musicToggle.transform);
    }

    private void SetScreenShake(bool isOn)
    {
        PlayerPrefs.SetInt(ScreenShakeKey, isOn ? 1 : 0);
        AudioManager.Play(AudioManager.Sfx.Pop);
        Punch(screenShakeLabel);
        Punch((RectTransform)screenShakeToggle.transform);
        // A little preview shake of the window so the player feels what it does.
        if (isOn)
        {
            settingsWindow.DOKill(true);
            settingsWindow.DOShakeAnchorPos(0.3f, 14f, 25).SetUpdate(true);
        }
    }

    private void SetQuality(int index)
    {
        ApplyQuality(index);
        PlayerPrefs.SetInt(QualityKey, index);
        Punch(qualityLabel);
    }

    private static void ApplyQuality(int index)
    {
        // Map Low / Medium / High onto however many quality levels the project has.
        int levels = QualitySettings.names.Length;
        if (levels == 0) return;
        int level = Mathf.RoundToInt(index / 2f * (levels - 1));
        QualitySettings.SetQualityLevel(Mathf.Clamp(level, 0, levels - 1), true);
    }

    private void UpdateValueTexts()
    {
        musicVolumeValue.text = Mathf.RoundToInt(musicVolumeSlider.value * 100f).ToString();
        sfxVolumeValue.text = Mathf.RoundToInt(sfxVolumeSlider.value * 100f).ToString();
    }

    private void Tick(RectTransform label)
    {
        // Rate-limited so dragging a slider sounds like a ratchet, not a buzz.
        if (Time.unscaledTime - _lastTickTime < 0.06f) return;
        _lastTickTime = Time.unscaledTime;
        AudioManager.Play(AudioManager.Sfx.Tick, 0.7f, 0.15f);
        Punch(label, 0.08f);
    }

    private static void Punch(RectTransform target, float strength = 0.15f)
    {
        if (target == null) return;
        target.DOKill(true);
        target.DOPunchScale(Vector3.one * strength, 0.25f, 6).SetUpdate(true);
    }
}
