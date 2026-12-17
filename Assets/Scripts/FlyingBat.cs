using UnityEngine;
using DG.Tweening;

/// <summary>
/// A bat that flaps across the sky on a wavy path, waits a bit, then flies again
/// from a random height and direction.
/// </summary>
public class FlyingBat : MonoBehaviour
{
    [SerializeField] private Vector2 waitRange = new Vector2(2f, 6f);
    [SerializeField] private Vector2 flightTimeRange = new Vector2(5f, 8f);
    [SerializeField] private Vector2 heightRange = new Vector2(0.55f, 0.9f);
    [SerializeField] private float waveAmplitude = 60f;
    [SerializeField] private float flapSpeed = 0.12f;

    private RectTransform _rect;
    private RectTransform _area;
    private Sequence _flight;

    private void Start()
    {
        _rect = (RectTransform)transform;
        _area = (RectTransform)_rect.parent;
        _rect.anchorMin = _rect.anchorMax = new Vector2(0.5f, 0.5f);

        // Flap: squash the wings quickly forever.
        _rect.DOScaleY(_rect.localScale.y * 0.55f, flapSpeed).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true);

        Fly(Random.Range(0f, 2f));
    }

    private void Fly(float delay)
    {
        Rect area = _area.rect;
        bool leftToRight = Random.value > 0.5f;
        float margin = 150f;
        float startX = leftToRight ? area.xMin - margin : area.xMax + margin;
        float endX = leftToRight ? area.xMax + margin : area.xMin - margin;
        float y = Mathf.Lerp(area.yMin, area.yMax, Random.Range(heightRange.x, heightRange.y));
        float time = Random.Range(flightTimeRange.x, flightTimeRange.y);

        Vector3 s = _rect.localScale;
        s.x = Mathf.Abs(s.x) * (leftToRight ? 1f : -1f);
        _rect.localScale = s;
        _rect.anchoredPosition = new Vector2(startX, y);

        _flight?.Kill();
        _flight = DOTween.Sequence().SetUpdate(true).SetDelay(delay);
        _flight.Append(_rect.DOAnchorPosX(endX, time).SetEase(Ease.Linear));
        _flight.Join(_rect.DOAnchorPosY(y + waveAmplitude, time / 4f).SetEase(Ease.InOutSine).SetLoops(4, LoopType.Yoyo));
        _flight.OnComplete(() => Fly(Random.Range(waitRange.x, waitRange.y)));
    }

    private void OnDestroy()
    {
        _flight?.Kill();
        transform.DOKill();
    }
}
