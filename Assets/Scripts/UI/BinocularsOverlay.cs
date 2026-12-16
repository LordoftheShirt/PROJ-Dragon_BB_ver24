using DG.Tweening;
using UnityEngine;

public class BinocularsOverlay : StaticInstance<BinocularsOverlay>
{
    [SerializeField] private float fadeDuration = 1;
    [SerializeField] private float scaleDuration = 1;
    [SerializeField] private Ease ease;
    [SerializeField] private float bigSize;
    private CanvasGroup _canvasGroup;

    private void Start()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.alpha = 0;
        transform.localScale = Vector2.one * bigSize;
    }

    public void Appear()
    {
        _canvasGroup.DOKill();
        _canvasGroup.DOFade(1, fadeDuration);
        transform.DOKill();
        transform.DOScale(1, scaleDuration).SetEase(ease);
    }
    public void Disappear()
    {
        _canvasGroup.DOKill();
        _canvasGroup.DOFade(0, fadeDuration);
        transform.DOKill();
        transform.DOScale(bigSize, scaleDuration).SetEase(ease);
    }
}
