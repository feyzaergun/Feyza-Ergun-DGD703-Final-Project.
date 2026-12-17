using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;

/// <summary>
/// Main Menu: intro animation (title letters drop, panel rises, buttons pop one by one),
/// Play / Customize / Settings / Quit, plus quick music and language buttons in the corner.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private SettingsController settings;
    [SerializeField] private CustomizePanel customize;
    [SerializeField] private CanvasGroup fadeOverlay;

    [Header("Intro")]
    [SerializeField] private RectTransform titleGroup;
    [SerializeField] private CanvasGroup taglineGroup;
    [SerializeField] private RectTransform menuPanel;
    [SerializeField] private CanvasGroup menuPanelGroup;
    [SerializeField] private RectTransform[] menuButtons;
    [SerializeField] private RectTransform[] cornerButtons;

    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button customizeButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button musicButton;
    [SerializeField] private Image musicButtonIcon;
    [SerializeField] private Sprite musicOnSprite;
    [SerializeField] private Sprite musicOffSprite;
    [SerializeField] private Button languageButton;
    [SerializeField] private TextMeshProUGUI languageButtonLabel;

    [Header("Scenes")]
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private float buttonDelay = 0.18f;

    private bool _leaving;

    private void Start()
    {
        Time.timeScale = 1f;
        playButton.onClick.AddListener(PlayGame);
        settingsButton.onClick.AddListener(OpenSettings);
        customizeButton.onClick.AddListener(() => DOVirtual.DelayedCall(buttonDelay * 0.5f, customize.Open).SetTarget(this));
        quitButton.onClick.AddListener(QuitGame);
        musicButton.onClick.AddListener(ToggleMusic);
        languageButton.onClick.AddListener(CycleLanguage);
        Localization.OnLanguageChanged += RefreshLanguageButton;

        RefreshMusicIcon();
        RefreshLanguageButton();
        PlayIntro();
    }

    private void OnDestroy()
    {
        Localization.OnLanguageChanged -= RefreshLanguageButton;
        DOTween.Kill(this);
    }

    private void PlayIntro()
    {
        menuPanelGroup.blocksRaycasts = false;
        fadeOverlay.alpha = 1f;
        fadeOverlay.blocksRaycasts = false;

        Sequence s = DOTween.Sequence().SetTarget(this).SetUpdate(true);
        s.Append(fadeOverlay.DOFade(0f, 0.6f));
        s.Join(taglineGroup.DOFade(0f, 0f));
        s.Insert(1.1f, taglineGroup.DOFade(1f, 0.5f));

        s.Insert(0.35f, menuPanel.DOAnchorPosY(-1400f, 0.8f).From(true).SetEase(Ease.OutBack, 0.9f));
        s.InsertCallback(0.35f, () => AudioManager.Play(AudioManager.Sfx.Whoosh, 0.7f));

        for (int i = 0; i < menuButtons.Length; i++)
        {
            RectTransform b = menuButtons[i];
            b.localScale = Vector3.zero;
            float at = 0.85f + i * 0.12f;
            s.Insert(at, b.DOScale(1f, 0.45f).SetEase(Ease.OutBack, 2f));
            s.InsertCallback(at, () => AudioManager.Play(AudioManager.Sfx.Pop, 0.5f, 0.15f));
        }

        for (int i = 0; i < cornerButtons.Length; i++)
        {
            RectTransform b = cornerButtons[i];
            b.localScale = Vector3.zero;
            s.Insert(1.3f + i * 0.1f, b.DOScale(1f, 0.4f).SetEase(Ease.OutBack, 2.5f));
        }

        s.OnComplete(() => menuPanelGroup.blocksRaycasts = true);
    }

    public void PlayGame()
    {
        if (_leaving) return;
        _leaving = true;
        fadeOverlay.blocksRaycasts = true;
        DOTween.Sequence().SetTarget(this).SetUpdate(true)
            .AppendInterval(buttonDelay)
            .Append(menuPanel.DOScale(0.9f, 0.25f).SetEase(Ease.InBack))
            .Join(fadeOverlay.DOFade(1f, 0.5f))
            .OnComplete(() => TweenSafety.LoadScene(gameSceneName));
    }

    public void OpenSettings()
    {
        DOVirtual.DelayedCall(buttonDelay * 0.5f, settings.OpenSettings).SetTarget(this);
    }

    public void QuitGame()
    {
        if (_leaving) return;
        _leaving = true;
        fadeOverlay.blocksRaycasts = true;
        fadeOverlay.DOFade(1f, 0.4f).SetDelay(buttonDelay).SetUpdate(true).OnComplete(() =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });
    }

    private void ToggleMusic()
    {
        if (AudioManager.Instance == null) return;
        AudioManager.Instance.SetMusicOn(!AudioManager.Instance.MusicOn);
        RefreshMusicIcon();
        musicButtonIcon.transform.DOKill(true);
        musicButtonIcon.transform.DOPunchRotation(new Vector3(0f, 0f, 25f), 0.4f, 8).SetUpdate(true);
    }

    private void RefreshMusicIcon()
    {
        bool on = AudioManager.Instance == null || AudioManager.Instance.MusicOn;
        musicButtonIcon.sprite = on ? musicOnSprite : musicOffSprite;
    }

    private void CycleLanguage() => Localization.NextLanguage();

    private void RefreshLanguageButton()
    {
        languageButtonLabel.text = Localization.LanguageCodes[(int)Localization.Current];
    }
}
