using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;

/// <summary>
/// Splash: logo pops in, the potion bar fills while the Main Menu loads in the background,
/// a pumpkin rides the bar, tips rotate, then a "done" burst and a fade into the Main Menu.
/// </summary>
public class SplashController : MonoBehaviour
{
    [Header("Logo")]
    [SerializeField] private RectTransform logoTransform;
    [SerializeField] private CanvasGroup logoCanvasGroup;
    [SerializeField] private RectTransform logoIcon;
    [SerializeField] private RectTransform logoGlow;
    [SerializeField] private CanvasGroup taglineGroup;

    [Header("Loading Bar")]
    [SerializeField] private RectTransform loadingBarContainer;
    [SerializeField] private CanvasGroup loadingBarGroup;
    [SerializeField] private Image loadingBarFill;
    [SerializeField] private RectTransform barRider;
    [SerializeField] private TextMeshProUGUI percentText;
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField, Range(0f, 1f)] private float barInnerStart = 0.12f;
    [SerializeField, Range(0f, 1f)] private float barInnerEnd = 0.885f;

    [Header("Tips")]
    [SerializeField] private LocalizedText tipText;
    [SerializeField] private string[] tipKeys = { "tip_1", "tip_2", "tip_3", "tip_4", "tip_5" };
    [SerializeField] private float tipInterval = 1.6f;

    [Header("Done Effect")]
    [SerializeField] private Image flashImage;
    [SerializeField] private RectTransform sparkleParent;
    [SerializeField] private Image sparklePrefab;
    [SerializeField] private int sparkleCount = 14;

    [Header("Exit")]
    [SerializeField] private CanvasGroup fadeOverlay;

    [Header("Timings")]
    [SerializeField] private float logoIntroDuration = 0.9f;
    [SerializeField] private float fillDuration = 3f;
    [SerializeField] private float fadeOutDuration = 0.6f;
    [SerializeField] private float dotInterval = 0.35f;
    [SerializeField] private string nextSceneName = "MainMenu";

    private AsyncOperation _loadOperation;
    private Sequence _sequence;
    private Tween _dotsTween;
    private Tween _tipsTween;
    private int _tipIndex;
    private float _riderMinX;
    private float _riderMaxX;

    private void Start()
    {
        logoCanvasGroup.alpha = 0f;
        logoTransform.localScale = Vector3.one * 0.4f;
        taglineGroup.alpha = 0f;
        loadingBarGroup.alpha = 0f;
        loadingBarFill.fillAmount = 0f;
        flashImage.color = new Color(1f, 0.9f, 0.6f, 0f);
        fadeOverlay.alpha = 1f;
        fadeOverlay.blocksRaycasts = true;

        // The bat-winged bar only fills between its wings, so the rider stays inside that part.
        float width = loadingBarFill.rectTransform.rect.width;
        float left = loadingBarFill.rectTransform.anchoredPosition.x - width * 0.5f;
        _riderMinX = left + width * barInnerStart;
        _riderMaxX = left + width * barInnerEnd;
        MoveRider(0f);

        StartCoroutine(PreloadNextScene());
        StartLoadingDots();
        PlaySplashSequence();
    }

    private IEnumerator PreloadNextScene()
    {
        _loadOperation = SceneManager.LoadSceneAsync(nextSceneName);
        if (_loadOperation == null) yield break;
        _loadOperation.allowSceneActivation = false;
        while (!_loadOperation.isDone) yield return null;
    }

    private void StartLoadingDots()
    {
        int dotCount = 0;
        UpdateLoadingLabel(0);
        _dotsTween = DOVirtual.DelayedCall(dotInterval, () =>
        {
            dotCount = (dotCount + 1) % 4;
            UpdateLoadingLabel(dotCount);
        }).SetLoops(-1);
    }

    private void UpdateLoadingLabel(int dots)
    {
        // Hidden dots keep the word from sliding left and right.
        loadingText.text = $"{Localization.Get("loading")}{new string('.', dots)}<alpha=#00>{new string('.', 3 - dots)}";
    }

    private void ShowNextTip()
    {
        if (tipKeys.Length == 0) return;
        CanvasGroup tipGroup = tipText.GetComponent<CanvasGroup>();
        tipGroup.DOKill();
        tipGroup.DOFade(0f, 0.2f).OnComplete(() =>
        {
            tipText.Key = tipKeys[_tipIndex % tipKeys.Length];
            _tipIndex++;
            RectTransform rt = (RectTransform)tipText.transform;
            rt.DOKill();
            rt.localScale = Vector3.one * 0.9f;
            rt.DOScale(1f, 0.35f).SetEase(Ease.OutBack);
            tipGroup.DOFade(1f, 0.25f);
        });
    }

    private void MoveRider(float fill)
    {
        if (barRider == null) return;
        Vector2 p = barRider.anchoredPosition;
        p.x = Mathf.Lerp(_riderMinX, _riderMaxX, Mathf.InverseLerp(barInnerStart, barInnerEnd, fill));
        barRider.anchoredPosition = p;
        if (percentText != null) percentText.text = $"{Mathf.RoundToInt(fill * 100f)}%";
    }

    private void PlaySplashSequence()
    {
        _sequence = DOTween.Sequence();

        // 1. Fade in from black and pop the logo.
        _sequence.Append(fadeOverlay.DOFade(0f, 0.5f));
        _sequence.Append(logoCanvasGroup.DOFade(1f, logoIntroDuration * 0.6f));
        _sequence.Join(logoTransform.DOScale(1f, logoIntroDuration).SetEase(Ease.OutElastic, 1.1f, 0.45f));
        _sequence.Join(logoIcon.DOLocalRotate(new Vector3(0f, 0f, 360f), logoIntroDuration, RotateMode.FastBeyond360).SetEase(Ease.OutCubic));
        _sequence.InsertCallback(0.5f, () => AudioManager.Play(AudioManager.Sfx.Whoosh));
        _sequence.Append(taglineGroup.DOFade(1f, 0.4f));
        _sequence.Join(((RectTransform)taglineGroup.transform).DOAnchorPosY(-40f, 0.4f).From(true).SetEase(Ease.OutBack));

        // 2. Bar slides up, then fills (eased so it feels like real loading).
        _sequence.Append(loadingBarGroup.DOFade(1f, 0.3f));
        _sequence.Join(loadingBarContainer.DOAnchorPosY(-80f, 0.45f).From(true).SetEase(Ease.OutBack));
        _sequence.AppendCallback(() =>
        {
            ShowNextTip();
            _tipsTween = DOVirtual.DelayedCall(tipInterval, ShowNextTip).SetLoops(-1);
        });
        _sequence.Append(loadingBarFill.DOFillAmount(1f, fillDuration).SetEase(Ease.InOutQuad)
            .OnUpdate(() => MoveRider(loadingBarFill.fillAmount)));

        // 3. Done: punch, flash, sparkles, chime.
        _sequence.AppendCallback(PlayDoneEffect);
        _sequence.Append(loadingBarContainer.DOPunchScale(Vector3.one * 0.15f, 0.45f, 8, 0.5f));
        _sequence.Join(logoTransform.DOPunchScale(Vector3.one * 0.12f, 0.45f, 8, 0.5f));
        _sequence.Join(flashImage.DOFade(0.55f, 0.08f).SetLoops(2, LoopType.Yoyo));
        _sequence.AppendInterval(0.45f);

        // 4. Fade out, then open the Main Menu.
        _sequence.Append(fadeOverlay.DOFade(1f, fadeOutDuration));
        _sequence.OnComplete(OpenMainMenu);
    }

    private void PlayDoneEffect()
    {
        _dotsTween?.Kill();
        _tipsTween?.Kill();
        loadingText.text = Localization.Get("ready");
        loadingText.transform.DOPunchScale(Vector3.one * 0.3f, 0.4f, 8);
        if (barRider != null)
            barRider.DOPunchRotation(new Vector3(0f, 0f, 30f), 0.5f, 10);
        AudioManager.Play(AudioManager.Sfx.Chime, 1f, 0f);
        SpawnSparkles();
    }

    private void SpawnSparkles()
    {
        if (sparklePrefab == null || sparkleParent == null) return;
        Vector2 origin = barRider != null ? barRider.anchoredPosition : Vector2.zero;

        for (int i = 0; i < sparkleCount; i++)
        {
            Image img = Instantiate(sparklePrefab, sparkleParent);
            GameObject go = img.gameObject;
            RectTransform rt = img.rectTransform;
            rt.sizeDelta = Vector2.one * Random.Range(28f, 56f);
            rt.anchoredPosition = origin;
            img.raycastTarget = false;

            float angle = (360f / sparkleCount) * i + Random.Range(-12f, 12f);
            Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            float distance = Random.Range(160f, 320f);

            Sequence s = DOTween.Sequence();
            s.Append(rt.DOAnchorPos(origin + dir * distance, 0.7f).SetEase(Ease.OutCubic));
            s.Join(rt.DORotate(new Vector3(0f, 0f, Random.Range(-360f, 360f)), 0.7f, RotateMode.FastBeyond360));
            s.Join(img.DOFade(0f, 0.7f).SetEase(Ease.InQuad));
            s.Join(rt.DOScale(0.2f, 0.7f));
            s.OnComplete(() => Destroy(go));
        }
    }

    private void OpenMainMenu()
    {
        TweenSafety.KillSceneTweens();
        if (_loadOperation != null) _loadOperation.allowSceneActivation = true;
        else TweenSafety.LoadScene(nextSceneName);
    }

    private void OnDestroy()
    {
        _sequence?.Kill();
        _dotsTween?.Kill();
        _tipsTween?.Kill();
    }
}
