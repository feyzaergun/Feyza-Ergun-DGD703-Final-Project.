using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

/// <summary>
/// "&lt;  Türkçe  &gt;" picker. The language name slides out and the new one slides in
/// from the side you pressed; every LocalizedText in the scene updates at once.
/// </summary>
public class LanguageSelector : MonoBehaviour
{
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private TextMeshProUGUI languageLabel;
    [SerializeField] private float slideDistance = 90f;

    private RectTransform _labelRect;
    private CanvasGroup _labelGroup;
    private Vector2 _labelHome;

    private void Awake()
    {
        _labelRect = languageLabel.rectTransform;
        _labelHome = _labelRect.anchoredPosition;
        _labelGroup = languageLabel.GetComponent<CanvasGroup>();
        if (_labelGroup == null) _labelGroup = languageLabel.gameObject.AddComponent<CanvasGroup>();

        previousButton.onClick.AddListener(() => Change(-1));
        nextButton.onClick.AddListener(() => Change(1));
        languageLabel.text = Localization.LanguageNames[(int)Localization.Current];
    }

    private void OnEnable()
    {
        languageLabel.text = Localization.LanguageNames[(int)Localization.Current];
    }

    private void Change(int direction)
    {
        Localization.NextLanguage(direction);
        AudioManager.Play(AudioManager.Sfx.Whoosh, 0.5f, 0.1f);

        _labelRect.DOKill();
        _labelGroup.DOKill();
        Sequence s = DOTween.Sequence().SetUpdate(true);
        s.Append(_labelRect.DOAnchorPos(_labelHome + Vector2.left * slideDistance * direction, 0.12f).SetEase(Ease.InQuad));
        s.Join(_labelGroup.DOFade(0f, 0.12f));
        s.AppendCallback(() =>
        {
            languageLabel.text = Localization.LanguageNames[(int)Localization.Current];
            _labelRect.anchoredPosition = _labelHome + Vector2.right * slideDistance * direction;
        });
        s.Append(_labelRect.DOAnchorPos(_labelHome, 0.3f).SetEase(Ease.OutBack));
        s.Join(_labelGroup.DOFade(1f, 0.2f));
    }
}
