using UnityEngine;
using TMPro;
using DG.Tweening;

/// <summary>
/// Puts the translated string for <see cref="key"/> into the TMP text on this object
/// and gives it a little pop whenever the language changes.
/// </summary>
[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] private string key;
    [SerializeField] private bool punchOnChange = true;

    private TMP_Text _text;
    private Vector3 _baseScale;

    public string Key
    {
        get => key;
        set { key = value; Refresh(false); }
    }

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
        _baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        Localization.OnLanguageChanged += HandleLanguageChanged;
        Refresh(false);
    }

    private void OnDisable()
    {
        Localization.OnLanguageChanged -= HandleLanguageChanged;
    }

    private void HandleLanguageChanged() => Refresh(punchOnChange);

    public void Refresh(bool animate)
    {
        if (_text == null) _text = GetComponent<TMP_Text>();
        _text.text = Localization.Get(key);

        if (!animate || !isActiveAndEnabled) return;
        transform.DOKill();
        transform.localScale = _baseScale;
        transform.DOPunchScale(Vector3.one * 0.18f, 0.35f, 7, 0.6f).SetUpdate(true);
    }

    private void OnDestroy() => transform.DOKill();
}
