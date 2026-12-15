using UnityEngine;
using DG.Tweening;

public class TitleBreathing : MonoBehaviour
{
    [SerializeField] private float targetScale = 1.06f;
    [SerializeField] private float duration = 1.4f;

    private void Start()
    {
        transform.DOScale(targetScale, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}