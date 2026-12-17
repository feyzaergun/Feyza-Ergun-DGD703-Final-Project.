using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

/// <summary>
/// Everything the player sees on the Game screen: HUD (hearts, moon bar, score, combo, night),
/// countdown, floating "+100" texts, sparkles, damage flash and shake,
/// and the Pause and Game Over panels.
/// </summary>
public class GameplayUIManager : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;
    [SerializeField] private Image moonBarFill;
    [SerializeField] private RectTransform moonBar;
    [SerializeField] private TextMeshProUGUI moonCounterText;
    [SerializeField] private RectTransform moonIcon;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI nightText;
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private TextMeshProUGUI curseText;
    [SerializeField] private Button pauseButton;

    [Header("Effects")]
    [SerializeField] private RectTransform playArea;
    [SerializeField] private RectTransform effectsLayer;
    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField] private Image damageFlash;
    [SerializeField] private Image sparklePrefab;
    [SerializeField] private TextMeshProUGUI floatingTextPrefab;
    [SerializeField] private Image effectImagePrefab;

    [Header("Events")]
    [SerializeField] private CanvasGroup mathGroup;
    [SerializeField] private RectTransform mathScroll;
    [SerializeField] private TextMeshProUGUI mathQuestionText;
    [SerializeField] private TextMeshProUGUI bannerText;
    [SerializeField] private Image rainGlow;
    [SerializeField] private Image comboRing;
    [SerializeField] private TextMeshProUGUI comboBurstText;
    [SerializeField] private RectTransform hud;

    [Header("Pause")]
    [SerializeField] private CanvasGroup pausePanel;
    [SerializeField] private RectTransform pauseWindow;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseSettingsButton;
    [SerializeField] private Button pauseMenuButton;
    [SerializeField] private SettingsController settings;

    [Header("Game Over")]
    [SerializeField] private CanvasGroup gameOverPanel;
    [SerializeField] private RectTransform gameOverWindow;
    [SerializeField] private TextMeshProUGUI gameOverTitleText;
    [SerializeField] private TextLetterWave gameOverTitleWave;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;
    [SerializeField] private TextMeshProUGUI newBestText;
    [SerializeField] private TextMeshProUGUI moonsEarnedText;
    [SerializeField] private Image resultIcon;
    [SerializeField] private Sprite winSprite;
    [SerializeField] private Sprite loseSprite;
    [SerializeField] private Button primaryButton;
    [SerializeField] private LocalizedText primaryButtonLabel;
    [SerializeField] private Button gameOverMenuButton;

    [Header("Transition")]
    [SerializeField] private CanvasGroup fadeOverlay;

    private MooncatcherGame _game;
    private int _night;
    private float _shownScore;
    private Tween _scoreTween;
    private bool _won;
    private Vector2 _mathHome;
    private Tween _mathBob;

    public bool SettingsOpen => settings != null && settings.IsOpen;

    public void Init(MooncatcherGame game, int lives, int target, int night)
    {
        _mathHome = mathScroll.anchoredPosition;
        mathGroup.alpha = 0f;
        bannerText.alpha = 0f;
        comboBurstText.alpha = 0f;
        comboRing.color = new Color(1f, 0.85f, 0.4f, 0f);
        rainGlow.color = new Color(1f, 0.85f, 0.4f, 0f);
        _game = game;
        _night = night;

        pauseButton.onClick.AddListener(_game.Pause);
        resumeButton.onClick.AddListener(_game.Resume);
        pauseSettingsButton.onClick.AddListener(() => settings.OpenSettings());
        pauseMenuButton.onClick.AddListener(_game.GoToMainMenu);
        primaryButton.onClick.AddListener(() => _game.PlayAgain(_won));
        gameOverMenuButton.onClick.AddListener(_game.GoToMainMenu);
        Localization.OnLanguageChanged += RefreshTexts;

        HidePanel(pausePanel);
        HidePanel(gameOverPanel);
        comboText.alpha = 0f;
        curseText.alpha = 0f;
        countdownText.alpha = 0f;
        damageFlash.color = new Color(1f, 0.15f, 0.2f, 0f);
        moonBarFill.fillAmount = 0f;

        for (int i = 0; i < hearts.Length; i++) hearts[i].sprite = i < lives ? fullHeartSprite : emptyHeartSprite;
        SetMoons(0, target, animate: false);
        scoreText.text = "0";
        RefreshTexts();

        fadeOverlay.alpha = 1f;
        fadeOverlay.blocksRaycasts = false;
        fadeOverlay.DOFade(0f, 0.5f).SetUpdate(true);
    }

    private void OnDestroy()
    {
        Localization.OnLanguageChanged -= RefreshTexts;
        _scoreTween?.Kill();
        _mathBob?.Kill();
        DOTween.Kill(this);
    }

    private void RefreshTexts()
    {
        nightText.text = Localization.Format("night", _night);
        if (curseText.alpha > 0f) curseText.text = Localization.Get("cursed");
    }

    private static void HidePanel(CanvasGroup panel)
    {
        panel.alpha = 0f;
        panel.blocksRaycasts = false;
        panel.interactable = false;
    }

    // ------------------------------------------------------------------ HUD

    public void PlayCountdown(Action onDone)
    {
        string[] steps = { "3", "2", "1", Localization.Get("go") };
        Sequence s = DOTween.Sequence().SetTarget(this).SetUpdate(true).AppendInterval(0.45f);
        for (int i = 0; i < steps.Length; i++)
        {
            string text = steps[i];
            bool last = i == steps.Length - 1;
            s.AppendCallback(() =>
            {
                countdownText.text = text;
                countdownText.alpha = 1f;
                countdownText.rectTransform.localScale = Vector3.one * 2.2f;
                countdownText.rectTransform.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(-12f, 12f));
                AudioManager.Play(last ? AudioManager.Sfx.Chime : AudioManager.Sfx.Pop, 1f, 0f);
            });
            s.Append(countdownText.rectTransform.DOScale(1f, 0.35f).SetEase(Ease.OutBack));
            s.Join(countdownText.rectTransform.DOLocalRotate(Vector3.zero, 0.35f).SetEase(Ease.OutBack));
            s.AppendInterval(last ? 0.25f : 0.3f);
            s.Append(countdownText.DOFade(0f, 0.15f));
            if (last) s.Join(countdownText.rectTransform.DOScale(1.6f, 0.15f));
        }
        s.OnComplete(() => onDone?.Invoke());
    }

    public void SetMoons(int moons, int target, bool animate = true)
    {
        moonCounterText.text = $"{moons}/{target}";
        float fill = target > 0 ? (float)moons / target : 0f;
        moonBarFill.DOKill();
        if (!animate)
        {
            moonBarFill.fillAmount = fill;
            return;
        }
        moonBarFill.DOFillAmount(fill, 0.35f).SetEase(Ease.OutCubic);
        Punch(moonCounterText.rectTransform, 0.3f);
        moonIcon.DOKill(true);
        moonIcon.DOPunchRotation(new Vector3(0f, 0f, 30f), 0.4f, 8);
        moonBar.DOKill(true);
        moonBar.DOPunchScale(new Vector3(0.04f, 0.12f, 0f), 0.3f, 6);
    }

    public void SetScore(int score)
    {
        _scoreTween?.Kill();
        _scoreTween = DOVirtual.Float(_shownScore, score, 0.4f, v =>
        {
            _shownScore = v;
            scoreText.text = Mathf.RoundToInt(v).ToString("N0");
        }).SetEase(Ease.OutCubic);
        Punch(scoreText.rectTransform, 0.2f);
    }

    public void SetCombo(int combo)
    {
        comboText.DOKill();
        comboText.rectTransform.DOKill(true);
        if (combo < 2)
        {
            comboText.DOFade(0f, 0.25f);
            return;
        }
        comboText.text = Localization.Format("combo", combo);
        comboText.alpha = 1f;
        float strength = Mathf.Min(0.15f + combo * 0.02f, 0.5f);
        comboText.rectTransform.DOPunchScale(Vector3.one * strength, 0.35f, 8);
        comboText.color = Color.Lerp(new Color(1f, 0.83f, 0.36f), new Color(1f, 0.4f, 0.2f), Mathf.Clamp01(combo / 20f));
    }

    public void SetLives(int lives, bool gained)
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            bool full = i < lives;
            Image heart = hearts[i];
            bool changed = (heart.sprite == fullHeartSprite) != full;
            heart.sprite = full ? fullHeartSprite : emptyHeartSprite;
            if (!changed) continue;

            heart.rectTransform.DOKill(true);
            if (gained)
            {
                heart.rectTransform.localScale = Vector3.zero;
                heart.rectTransform.DOScale(1f, 0.5f).SetEase(Ease.OutElastic);
            }
            else
            {
                heart.rectTransform.DOPunchScale(Vector3.one * 0.6f, 0.5f, 10);
                heart.rectTransform.DOShakeAnchorPos(0.5f, 14f, 30);
            }
        }
    }

    public void SetCursed(bool cursed)
    {
        curseText.DOKill();
        curseText.rectTransform.DOKill(true);
        if (cursed)
        {
            curseText.text = Localization.Get("cursed");
            curseText.alpha = 1f;
            curseText.rectTransform.DOPunchScale(Vector3.one * 0.3f, 0.4f, 8);
            curseText.DOFade(0.35f, 0.45f).SetLoops(-1, LoopType.Yoyo);
        }
        else
        {
            curseText.DOFade(0f, 0.25f);
        }
    }

    public void Damage()
    {
        damageFlash.DOKill();
        damageFlash.color = new Color(1f, 0.15f, 0.2f, 0.4f);
        damageFlash.DOFade(0f, 0.45f);
        if (SettingsController.ScreenShake)
        {
            playArea.DOKill(true);
            playArea.DOShakeAnchorPos(0.35f, 28f, 25);
        }
    }

    // ------------------------------------------------------------------ effects

    public void FloatingText(Vector2 at, string text, Color color, float scale)
    {
        TextMeshProUGUI label = Instantiate(floatingTextPrefab, effectsLayer);
        GameObject go = label.gameObject;
        RectTransform rt = label.rectTransform;
        rt.sizeDelta = new Vector2(700, 100);
        rt.anchoredPosition = at + new Vector2(0f, 60f);
        label.fontSize = 54 * scale;
        label.color = color;
        label.text = text;
        TurkishLetters.Attach(label);
        label.raycastTarget = false;

        rt.localScale = Vector3.one * 0.3f;
        Sequence s = DOTween.Sequence().SetTarget(this).SetUpdate(true);
        s.Append(rt.DOScale(1f, 0.25f).SetEase(Ease.OutBack));
        s.Join(rt.DOAnchorPosY(rt.anchoredPosition.y + 160f, 0.9f).SetEase(Ease.OutCubic));
        s.Insert(0.55f, label.DOFade(0f, 0.35f));
        s.SetLink(go);
        s.OnComplete(() => Destroy(go));
        s.OnKill(() => { if (go != null) Destroy(go); });
    }

    public void Sparkles(Vector2 at, Color color, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Image img = Instantiate(sparklePrefab, effectsLayer);
            GameObject go = img.gameObject;
            RectTransform rt = img.rectTransform;
            rt.sizeDelta = Vector2.one * UnityEngine.Random.Range(24f, 48f);
            rt.anchoredPosition = at;
            img.color = color;
            img.raycastTarget = false;

            float angle = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;
            Vector2 target = at + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * UnityEngine.Random.Range(70f, 170f);
            Sequence s = DOTween.Sequence().SetTarget(this).SetUpdate(true);
            s.Append(rt.DOAnchorPos(target, 0.5f).SetEase(Ease.OutCubic));
            s.Join(img.DOFade(0f, 0.5f).SetEase(Ease.InQuad));
            s.Join(rt.DOScale(0.2f, 0.5f));
            s.SetLink(go);
            s.OnComplete(() => Destroy(go));
            s.OnKill(() => { if (go != null) Destroy(go); });
        }
    }

    // ------------------------------------------------------------------ panels

    public void ShowPause(bool show)
    {
        pausePanel.DOKill();
        pauseWindow.DOKill();
        if (show)
        {
            AudioManager.Play(AudioManager.Sfx.Whoosh, 0.8f);
            pausePanel.blocksRaycasts = true;
            pausePanel.interactable = true;
            pausePanel.DOFade(1f, 0.2f).SetUpdate(true);
            pauseWindow.localScale = new Vector3(0.5f, 0.3f, 1f);
            pauseWindow.DOScale(1f, 0.5f).SetEase(Ease.OutElastic, 1f, 0.5f).SetUpdate(true);
        }
        else
        {
            pausePanel.blocksRaycasts = false;
            pausePanel.interactable = false;
            pauseWindow.DOScale(new Vector3(0.7f, 0.5f, 1f), 0.18f).SetEase(Ease.InBack).SetUpdate(true);
            pausePanel.DOFade(0f, 0.18f).SetUpdate(true);
        }
    }

    public void ShowGameOver(bool won, int score, int best, bool newBest, int earned)
    {
        _won = won;
        gameOverTitleText.text = Localization.Get(won ? "night_clear" : "game_over");
        gameOverTitleWave.PlayIntro();
        resultIcon.sprite = won ? winSprite : loseSprite;
        primaryButtonLabel.Key = won ? "next_night" : "try_again";
        bestScoreText.text = $"{Localization.Get("best")}: {best:N0}";
        newBestText.alpha = 0f;
        finalScoreText.text = "0";
        moonsEarnedText.text = $"+{earned}";
        moonsEarnedText.alpha = 0f;

        AudioManager.Play(won ? AudioManager.Sfx.Chime : AudioManager.Sfx.Whoosh, 1f, 0f);
        gameOverPanel.blocksRaycasts = true;
        gameOverPanel.interactable = true;

        Sequence s = DOTween.Sequence().SetTarget(this).SetUpdate(true);
        s.Append(gameOverPanel.DOFade(1f, 0.3f));
        gameOverWindow.localScale = Vector3.zero;
        s.Join(gameOverWindow.DOScale(1f, 0.6f).SetEase(Ease.OutBack, 1.4f));
        resultIcon.rectTransform.localScale = Vector3.zero;
        s.Append(resultIcon.rectTransform.DOScale(1f, 0.5f).SetEase(Ease.OutElastic));
        s.Join(resultIcon.rectTransform.DOLocalRotate(new Vector3(0f, 0f, 360f), 0.5f, RotateMode.FastBeyond360));
        s.Append(DOVirtual.Float(0f, score, 0.9f, v => finalScoreText.text = Mathf.RoundToInt(v).ToString("N0")).SetEase(Ease.OutCubic));
        s.Append(finalScoreText.rectTransform.DOPunchScale(Vector3.one * 0.3f, 0.35f, 8));
        s.AppendCallback(() => AudioManager.Play(AudioManager.Sfx.Pop, 1f, 0f));
        s.Append(moonsEarnedText.DOFade(1f, 0.2f));
        s.Join(moonsEarnedText.rectTransform.DOPunchScale(Vector3.one * 0.4f, 0.4f, 8));
        if (newBest && score > 0)
        {
            s.AppendCallback(() =>
            {
                newBestText.text = Localization.Get("new_best");
                newBestText.alpha = 1f;
                AudioManager.Play(AudioManager.Sfx.Chime, 1f, 0f);
                Sparkles(Vector2.zero, new Color(1f, 0.85f, 0.4f), 16);
                newBestText.rectTransform.DOScale(1.12f, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
            });
        }
        if (won)
        {
            for (int i = 0; i < 5; i++)
                s.InsertCallback(0.3f + i * 0.15f, () => Sparkles(new Vector2(UnityEngine.Random.Range(-350f, 350f), UnityEngine.Random.Range(-100f, 500f)), new Color(1f, 0.85f, 0.4f), 10));
        }
    }

    // ------------------------------------------------------------------ events

    private static readonly Color MathInk = new Color(0.23f, 0.14f, 0.35f);

    public void ShowMathSpell(string question)
    {
        mathGroup.DOKill();
        StopMathBob();
        mathQuestionText.text = question;
        mathQuestionText.color = MathInk;
        Banner(Localization.Get("math_spell"), new Color(0.8f, 0.6f, 1f));

        mathGroup.alpha = 1f;
        Sequence s = DOTween.Sequence().SetTarget(this);
        mathScroll.localScale = new Vector3(1f, 0.05f, 1f);
        s.AppendInterval(0.45f);
        s.Append(mathScroll.DOScaleY(1f, 0.45f).SetEase(Ease.OutBack, 2f)); // the scroll unrolls
        s.Join(mathQuestionText.rectTransform.DOPunchScale(Vector3.one * 0.3f, 0.5f, 6));
        s.AppendCallback(() => _mathBob = mathScroll.DOAnchorPosY(_mathHome.y + 10f, 0.8f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo));
    }

    /// <summary>Stops the scroll's idle bob and puts it back exactly where the scene placed it.</summary>
    private void StopMathBob()
    {
        _mathBob?.Kill();
        _mathBob = null;
        mathScroll.DOKill(true);
        mathScroll.anchoredPosition = _mathHome;
    }

    /// <summary>null = nobody caught an answer.</summary>
    public void ResolveMathSpell(bool? correct)
    {
        if (mathGroup.alpha <= 0f) return;
        StopMathBob();
        if (correct == true)
        {
            mathQuestionText.color = new Color(0.18f, 0.55f, 0.23f);
            mathScroll.DOPunchScale(Vector3.one * 0.2f, 0.4f, 8).SetUpdate(true);
        }
        else if (correct == false)
        {
            mathQuestionText.color = new Color(0.79f, 0.19f, 0.17f);
            mathScroll.DOShakeAnchorPos(0.4f, 20f, 30).SetUpdate(true).OnComplete(() => mathScroll.anchoredPosition = _mathHome);
        }
        mathGroup.DOKill();
        mathGroup.DOFade(0f, 0.3f).SetDelay(0.5f).SetUpdate(true);
    }

    /// <summary>Big title that slams into the middle of the screen and floats away.</summary>
    public void Banner(string text, Color color)
    {
        bannerText.DOKill();
        RectTransform rt = bannerText.rectTransform;
        rt.DOKill(true);
        bannerText.text = text;
        bannerText.color = color;
        bannerText.alpha = 1f;
        rt.localScale = Vector3.one * 3f;
        rt.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(-10f, 10f));
        Sequence s = DOTween.Sequence().SetTarget(this);
        s.Append(rt.DOScale(1f, 0.35f).SetEase(Ease.OutBack));
        s.Join(rt.DOLocalRotate(Vector3.zero, 0.35f).SetEase(Ease.OutBack));
        s.AppendCallback(() =>
        {
            if (!SettingsController.ScreenShake) return;
            playArea.DOKill(true);
            playArea.DOShakeAnchorPos(0.25f, 16f, 20);
        });
        s.AppendInterval(0.7f);
        s.Append(bannerText.DOFade(0f, 0.3f));
        s.Join(rt.DOScale(1.3f, 0.3f));
    }

    public void SetMoonRain(bool on)
    {
        rainGlow.DOKill();
        if (on)
        {
            rainGlow.color = new Color(1f, 0.85f, 0.4f, 0f);
            rainGlow.DOFade(0.45f, 0.4f).OnComplete(() => rainGlow.DOFade(0.2f, 0.5f).SetLoops(-1, LoopType.Yoyo));
        }
        else
        {
            rainGlow.DOFade(0f, 0.5f).SetUpdate(true);
        }
    }

    public void ComboMilestone(int multiplier)
    {
        comboBurstText.DOKill();
        comboRing.DOKill();
        comboBurstText.rectTransform.DOKill(true);
        comboRing.rectTransform.DOKill(true);

        comboBurstText.text = $"x{multiplier}!";
        comboBurstText.alpha = 1f;
        comboBurstText.rectTransform.localScale = Vector3.one * 0.2f;
        comboBurstText.rectTransform.DOScale(1f, 0.45f).SetEase(Ease.OutElastic, 1.2f, 0.4f).SetUpdate(true);
        comboBurstText.DOFade(0f, 0.35f).SetDelay(0.7f).SetUpdate(true);

        comboRing.color = new Color(1f, 0.75f, 0.3f, 0.8f);
        comboRing.rectTransform.localScale = Vector3.one * 0.2f;
        comboRing.rectTransform.DOScale(3.2f, 0.6f).SetEase(Ease.OutCubic).SetUpdate(true);
        comboRing.DOFade(0f, 0.6f).SetUpdate(true);

        hud.DOKill(true);
        hud.DOPunchScale(Vector3.one * 0.04f, 0.35f, 6).SetUpdate(true);
        Sparkles(comboBurstText.rectTransform.anchoredPosition + new Vector2(0f, -200f), new Color(1f, 0.6f, 0.25f), 16);
    }

    /// <summary>A little moon arcs from where it was caught up into the HUD moon bar.</summary>
    public void FlyMoonToBar(Vector2 from, Sprite sprite, Action onArrive)
    {
        Image img = Instantiate(effectImagePrefab, effectsLayer);
        GameObject go = img.gameObject;
        RectTransform rt = img.rectTransform;
        rt.sizeDelta = Vector2.one * 80f;
        rt.anchoredPosition = from;
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;

        Vector2 target = effectsLayer.InverseTransformPoint(moonIcon.position);
        Sequence s = DOTween.Sequence().SetTarget(this);
        s.SetUpdate(true);
        s.Append(rt.DOJumpAnchorPos(target, 260f, 1, 0.55f).SetEase(Ease.InQuad));
        s.Join(rt.DOScale(0.6f, 0.55f));
        s.Join(rt.DOLocalRotate(new Vector3(0, 0, 540f), 0.55f, RotateMode.FastBeyond360));
        s.SetLink(go);
        s.OnComplete(() =>
        {
            Destroy(go);
            onArrive?.Invoke();
        });
        s.OnKill(() => { if (go != null) Destroy(go); });
    }

    public void FadeOut(Action onDone)
    {
        fadeOverlay.DOKill();
        fadeOverlay.blocksRaycasts = true;
        fadeOverlay.DOFade(1f, 0.45f).SetUpdate(true).OnComplete(() => onDone?.Invoke());
    }

    private static void Punch(RectTransform target, float strength)
    {
        target.DOKill(true);
        target.DOPunchScale(Vector3.one * strength, 0.3f, 7);
    }
}
