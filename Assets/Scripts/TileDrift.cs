using UnityEngine;
using DG.Tweening;

/// <summary>
/// Slides a tiled image (fog, clouds) sideways forever. The rect is one tile wider
/// than needed, so jumping back by exactly one tile is invisible.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class TileDrift : MonoBehaviour
{
    [SerializeField] private float tileWidth = 1024f;
    [SerializeField] private float secondsPerTile = 30f;
    [SerializeField] private bool moveLeft = true;

    private void Start()
    {
        var rt = (RectTransform)transform;
        Vector2 start = rt.anchoredPosition;
        float target = start.x + (moveLeft ? -tileWidth : tileWidth);
        rt.DOAnchorPosX(target, secondsPerTile).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart).SetUpdate(true);
    }

    private void OnDestroy() => transform.DOKill();
}
