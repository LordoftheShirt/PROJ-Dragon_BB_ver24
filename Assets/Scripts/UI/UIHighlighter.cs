using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[LoadOnInit]
public class UIHighlighter : SingletonPersistent<UIHighlighter>
{
    public static bool UsingNavigation { get; private set; }

    private EventSystem _eventSystem;

    [SerializeField] private RectTransform rect;
    [SerializeField] private float lerpDelta;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeTime;

    [Space]
    [SerializeField] private InputActionReference[] navigationInputs;
    [SerializeField] private InputActionReference mousePosInput;

    private bool _visible = false;

    private Vector2 _targetPos;
    private Vector2 _targetSize;

    protected override void Awake()
    {
        base.Awake();

        foreach (var input in navigationInputs)
        {
            input.action.performed += OnNavigationInput;
        }

        mousePosInput.action.performed += OnMousePosInput;
    }

    private void OnNavigationInput(InputAction.CallbackContext ctx)
    {
        UsingNavigation = true;
    }

    private void OnMousePosInput(InputAction.CallbackContext ctx)
    {
        UsingNavigation = false;
    }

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
