using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

/// <summary>
/// Three tab buttons (Low / Medium / High). The selected one gets the active sprite
/// and bounces up; the others drop back.
/// </summary>
public class QualitySelector : MonoBehaviour
{
    [SerializeField] private Button[] options;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite inactiveSprite;
    [SerializeField] private float raiseAmount = 8f;

    public event Action<int> OnIndexChanged;

    private int _index = -1;
    private float[] _baseY;

    public int Index => _index;

    private void Awake()
    {
        if (_baseY != null) return;
        _baseY = new float[options.Length];
        for (int i = 0; i < options.Length; i++)
        {
            int captured = i;
            _baseY[i] = ((RectTransform)options[i].transform).anchoredPosition.y;
            options[i].onClick.AddListener(() => Select(captured));
        }
    }

    public void Select(int index)
    {
        if (index == _index) return;
        SetIndexWithoutNotify(index);
        AudioManager.Play(AudioManager.Sfx.Pop);
        OnIndexChanged?.Invoke(_index);
    }

    public void SetIndexWithoutNotify(int index)
    {
        if (_baseY == null) Awake();
        _index = Mathf.Clamp(index, 0, options.Length - 1);

        for (int i = 0; i < options.Length; i++)
        {
            bool active = i == _index;
            var image = (Image)options[i].targetGraphic;
            image.sprite = active ? activeSprite : inactiveSprite;

            var rt = (RectTransform)options[i].transform;
            rt.DOKill();
            rt.DOAnchorPosY(_baseY[i] + (active ? raiseAmount : 0f), 0.25f).SetEase(Ease.OutBack).SetUpdate(true);
        }
    }
}
