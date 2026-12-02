using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

[LoadOnInit]
public class UIHighlighter : SingletonPersistent<UIHighlighter>
{
    private EventSystem _eventSystem;

    [SerializeField] private RectTransform rect;
    [SerializeField] private float lerpDelta;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeTime;

    private bool _visible = false;

    private Vector2 _targetPos;
    private Vector2 _targetSize;

    private void LateUpdate()
    {
        if (_eventSystem == null)
        {
            _eventSystem = EventSystem.current;

            if (_eventSystem == null)
            {
                SetVisibility(false);
                UpdatePosition();
                return;
            }
        }

        if (_eventSystem.currentSelectedGameObject == null || !_eventSystem.currentSelectedGameObject.activeInHierarchy || !(_eventSystem.currentSelectedGameObject.transform is RectTransform selectedRect))
        {
            SetVisibility(false);
            UpdatePosition();
            return;
        }

        _targetPos = selectedRect.position;
        _targetSize = selectedRect.rect.size;

        if (!_visible)
        {
            rect.position = _targetPos;
            rect.sizeDelta = _targetSize;
        }

        SetVisibility(true);
        UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (canvasGroup.alpha <= 0) return;

        rect.position = Vector2.Lerp(rect.position, _targetPos, lerpDelta * Time.unscaledDeltaTime);
        rect.sizeDelta = Vector2.Lerp(rect.sizeDelta, _targetSize, lerpDelta * Time.unscaledDeltaTime);
    }

    private void SetVisibility(bool visible)
    {
        if (_visible == visible) return;
        _visible = visible;

        canvasGroup.DOKill();
        canvasGroup.DOFade(visible ? 1 : 0, fadeTime).SetUpdate(true);
    }
}
