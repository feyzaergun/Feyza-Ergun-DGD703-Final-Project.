using UnityEngine;
using DG.Tweening;

/// <summary>
/// Endless spooky idle motion for decorations: bobbing, swaying, pulsing or twinkling.
/// Each object gets a random phase so a group never moves in lockstep.
/// </summary>
public class FloatingMotion : MonoBehaviour
{
    [SerializeField] private float bobDistance = 18f;
    [SerializeField] private float bobDuration = 2.2f;
    [SerializeField] private float swayDegrees = 6f;
    [SerializeField] private float swayDuration = 2.8f;
    [SerializeField] private float pulseScale = 0f;
    [SerializeField] private float pulseDuration = 1.6f;
    [SerializeField] private float twinkleMinAlpha = 1f;
    [SerializeField] private float twinkleDuration = 1.2f;

    private RectTransform _rect;
    private CanvasGroup _group;

    private void Start()
    {
        _rect = (RectTransform)transform;
        float delay = Random.Range(0f, 1.5f);

        if (bobDistance != 0f)
        {
            _rect.DOAnchorPosY(_rect.anchoredPosition.y + bobDistance, bobDuration * Random.Range(0.85f, 1.15f))
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetDelay(delay).SetUpdate(true);
        }

        if (swayDegrees != 0f)
        {
            _rect.localRotation = Quaternion.Euler(0f, 0f, -swayDegrees);
            _rect.DOLocalRotate(new Vector3(0f, 0f, swayDegrees), swayDuration * Random.Range(0.85f, 1.15f))
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetDelay(delay).SetUpdate(true);
        }

        if (pulseScale != 0f)
        {
            _rect.DOScale(_rect.localScale * (1f + pulseScale), pulseDuration)
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetDelay(delay).SetUpdate(true);
        }

        if (twinkleMinAlpha < 1f)
        {
            _group = GetComponent<CanvasGroup>();
            if (_group == null) _group = gameObject.AddComponent<CanvasGroup>();
            _group.blocksRaycasts = false;
            _group.DOFade(twinkleMinAlpha, twinkleDuration * Random.Range(0.6f, 1.6f))
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetDelay(delay).SetUpdate(true);
        }
    }

    private void OnDestroy()
    {
        transform.DOKill();
        if (_group != null) _group.DOKill();
    }
}
