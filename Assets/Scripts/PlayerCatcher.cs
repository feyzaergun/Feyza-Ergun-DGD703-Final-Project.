using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

/// <summary>
/// The moon jar. Moves with A/D or arrows, mouse/touch drag or the on-screen arrows,
/// leans into its movement, squashes when it catches something and glows as it fills up.
/// </summary>
public class PlayerCatcher : MonoBehaviour
{
    [SerializeField] private RectTransform playArea;
    [SerializeField] private RectTransform visual;
    [SerializeField] private Image jarImage;
    [SerializeField] private Image fillImage;
    [SerializeField] private Image jarGlow;
    [SerializeField] private HoldButton leftButton;
    [SerializeField] private HoldButton rightButton;
    [SerializeField] private float moveSpeed = 1500f;
    [SerializeField] private float acceleration = 14f;
    [SerializeField] private float maxTilt = 12f;

    private RectTransform _rect;
    private float _velocity;
    private float _wideScale = 1f;
    private Tween _curseTween;
    private Tween _throb;

    public bool InputEnabled { get; set; }
    public bool Reversed { get; private set; }

    public RectTransform Rect => _rect;
    public float HalfWidth => _rect.rect.width * 0.5f * _wideScale;
    /// <summary>Y of the jar's mouth, in play-area coordinates.</summary>
    public float MouthY => _rect.localPosition.y + _rect.rect.height * 0.35f;

    private void Awake()
    {
        _rect = (RectTransform)transform;
        fillImage.fillAmount = 0f;
        jarGlow.color = new Color(jarGlow.color.r, jarGlow.color.g, jarGlow.color.b, 0f);
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        float limit = playArea.rect.width * 0.5f - HalfWidth;
        Vector2 p = _rect.anchoredPosition;

        if (InputEnabled)
        {
            float dir = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) || (leftButton != null && leftButton.IsHeld)) dir -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) || (rightButton != null && rightButton.IsHeld)) dir += 1f;
            bool usingButtons = (leftButton != null && leftButton.IsHeld) || (rightButton != null && rightButton.IsHeld);

            if (!usingButtons && Input.GetMouseButton(0) && !PointerOverUi())
            {
                // Drag: follow the finger / mouse.
                RectTransformUtility.ScreenPointToLocalPointInRectangle(playArea, Input.mousePosition, null, out Vector2 local);
                float target = Reversed ? -local.x : local.x;
                _velocity = Mathf.Clamp((target - p.x) * 12f, -moveSpeed * 1.4f, moveSpeed * 1.4f);
            }
            else
            {
                if (Reversed) dir = -dir;
                _velocity = Mathf.Lerp(_velocity, dir * moveSpeed, acceleration * dt);
            }
        }
        else
        {
            _velocity = Mathf.Lerp(_velocity, 0f, acceleration * dt);
        }

        p.x = Mathf.Clamp(p.x + _velocity * dt, -limit, limit);
        if (Mathf.Abs(p.x) >= limit - 0.01f) _velocity = 0f;
        _rect.anchoredPosition = p;

        // Lean into the movement.
        float tilt = -_velocity / moveSpeed * maxTilt;
        visual.localRotation = Quaternion.Lerp(visual.localRotation, Quaternion.Euler(0f, 0f, tilt), 12f * dt);
    }

    private static bool PointerOverUi()
    {
        if (EventSystem.current == null) return false;
        if (Input.touchCount > 0) return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
        return EventSystem.current.IsPointerOverGameObject();
    }

    public void SetFill(float amount)
    {
        fillImage.DOKill();
        fillImage.DOFillAmount(amount, 0.35f).SetEase(Ease.OutBack);
        jarGlow.DOKill();
        jarGlow.DOFade(Mathf.Lerp(0.15f, 0.8f, amount), 0.35f);
        // Almost full: the jar starts to throb like a heartbeat.
        if (amount >= 0.8f && _throb == null)
            _throb = jarGlow.rectTransform.DOScale(1.18f, 0.35f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    public void PlayCatch(bool good)
    {
        visual.DOKill(true);
        visual.localScale = Vector3.one;
        visual.DOPunchScale(good ? new Vector3(0.22f, -0.18f, 0f) : new Vector3(-0.1f, 0.12f, 0f), 0.35f, 6, 0.6f);
    }

    public void PlayHit()
    {
        visual.DOKill(true);
        visual.DOShakeAnchorPos(0.4f, 24f, 30);
        jarImage.DOKill();
        jarImage.color = new Color(1f, 0.45f, 0.45f);
        jarImage.DOColor(Reversed ? CurseColor : Color.white, 0.4f);
    }

    private static readonly Color CurseColor = new Color(0.75f, 0.55f, 1f);

    public void SetWide(bool wide)
    {
        _wideScale = wide ? 1.45f : 1f;
        _rect.DOKill();
        _rect.DOScaleX(_wideScale, 0.4f).SetEase(Ease.OutElastic, 1.1f, 0.5f);
    }

    public void SetCursed(bool cursed)
    {
        Reversed = cursed;
        jarImage.DOKill();
        jarImage.DOColor(cursed ? CurseColor : Color.white, 0.3f);
        _curseTween?.Kill();
        jarGlow.transform.localRotation = Quaternion.identity;
        if (cursed)
            _curseTween = jarImage.rectTransform.DOShakeRotation(4f, new Vector3(0f, 0f, 8f), 6, 90f, false).SetLoops(-1);
        else
            jarImage.rectTransform.DOLocalRotate(Vector3.zero, 0.2f);
    }

    private void OnDestroy()
    {
        _throb?.Kill();
        _curseTween?.Kill();
        DOTween.Kill(transform);
        visual.DOKill();
        fillImage.DOKill();
        jarGlow.DOKill();
        jarImage.DOKill();
        jarImage.rectTransform.DOKill();
    }
}
