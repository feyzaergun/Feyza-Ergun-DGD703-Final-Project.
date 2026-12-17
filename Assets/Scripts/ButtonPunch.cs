using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

/// <summary>
/// Juicy button feedback: grows and wiggles on hover, squashes on press,
/// punches on click and plays the matching sound.
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float punchStrength = 0.15f;
    [SerializeField] private float duration = 0.3f;
    [SerializeField] private float hoverScale = 1.06f;
    [SerializeField] private float hoverTilt = 2.5f;
    [SerializeField] private bool playSounds = true;

    private Button _button;
    private Vector3 _originalScale;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _originalScale = transform.localScale;
        _button.onClick.AddListener(PlayPunch);
    }

    public void PlayPunch()
    {
        transform.DOKill();
        transform.localScale = _originalScale;
        transform.localRotation = Quaternion.identity;
        transform.DOPunchScale(Vector3.one * punchStrength, duration, vibrato: 7, elasticity: 0.6f)
            .SetUpdate(true);
        if (playSounds) AudioManager.Play(AudioManager.Sfx.Click);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!_button.interactable) return;
        transform.DOKill();
        transform.DOScale(_originalScale * hoverScale, 0.18f).SetEase(Ease.OutBack).SetUpdate(true);
        transform.DOPunchRotation(new Vector3(0f, 0f, hoverTilt), 0.35f, 6, 0.8f).SetUpdate(true);
        if (playSounds) AudioManager.Play(AudioManager.Sfx.Hover, 0.6f, 0.1f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOKill();
        transform.DOScale(_originalScale, 0.18f).SetEase(Ease.OutQuad).SetUpdate(true);
        transform.DOLocalRotate(Vector3.zero, 0.15f).SetUpdate(true);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!_button.interactable) return;
        transform.DOKill();
        transform.DOScale(new Vector3(_originalScale.x * 1.05f, _originalScale.y * 0.9f, 1f), 0.08f).SetUpdate(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // Click (or cancel) follows; PlayPunch resets the scale on click.
        if (!eventData.pointerCurrentRaycast.isValid)
            transform.DOScale(_originalScale, 0.15f).SetUpdate(true);
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = _originalScale;
        transform.localRotation = Quaternion.identity;
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
