using DG.Tweening;
using FMODUnity;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingUIDropdown : MonoBehaviour
{
    public string Name
    {
        get => nameText.text;
        set => nameText.text = value;
    }

    public bool IsOpen
    {
        get => _isOpen;
        set
        {
            if (_isOpen == value) return;

            _isOpen = value;

            if (value)
            {
                CraftingUI.OpenedDropdowns.Add(Name);
            }
            else
            {
                CraftingUI.OpenedDropdowns.Remove(Name);
            }
        }
    }
    private bool _isOpen;

    public RectTransform Content => content;

    public Selectable Selectable => selectable;

    public RectTransform Rect
    {
        get
        {
            if (_rect == null)
            {
                _rect = transform as RectTransform;
            }

            return _rect;
        }
    }
    private RectTransform _rect;
    public float StartHeight
    {
        get
        {
            TrySetStartHeight();

            return _startHeight.Value;
        }
    }
    private float? _startHeight;

    [SerializeField] private TMP_Text nameText;
    [SerializeField] private RectTransform arrow;

    [Space]
    [SerializeField] private RectTransform content;
    [SerializeField] private CanvasGroup contentGroup;
    [SerializeField] private LayoutGroup contentLayoutGroup;
    [SerializeField] private ContentSizeFitter contentSizeFitter;

    [Header("Button")]
    [SerializeField] private Image button;
    [SerializeField] private Color buttonOpenColor;
    private Color _buttonCloseColor;

    [Header("Tween")]
    [SerializeField] private float tweenDuration = 0.3f;
    [SerializeField] private Ease tweenEase;

    [Header("Selectable")]
    [SerializeField] private Selectable selectable;
    [SerializeField] private EventReference collapseSfx;
    [SerializeField] private EventReference expandSfx;

    public CraftingUI CraftingUI
    {
        get
        {
            if (_craftingUI == null)
            {
                _craftingUI = GetComponentInParent<CraftingUI>(true);
            }

            return _craftingUI;
        }
    }
    private CraftingUI _craftingUI;

    private void Awake()
    {
        TrySetStartHeight();

        _buttonCloseColor = button.color;
    }

    private IEnumerator Start()
    {
        Rebuild();

        Rect.sizeDelta = GetCurrentSize();

        contentGroup.blocksRaycasts = IsOpen;

        yield return null;

        Rect.sizeDelta = GetCurrentSize();

        contentGroup.blocksRaycasts = IsOpen;
    }

    private void TrySetStartHeight()
    {
        if (!_startHeight.HasValue)
        {
            _startHeight = Rect.sizeDelta.y;
        }
    }

    private void OnEnable()
    {
        UpdatePos();
        StartCoroutine(DelayUpdatePos());
    }

    private IEnumerator DelayUpdatePos()
    {
        yield return null;
        UpdatePos();
        Rect.sizeDelta = GetCurrentSize();
    }

    private void Rebuild()
    {
        contentLayoutGroup.CalculateLayoutInputHorizontal();
        contentLayoutGroup.CalculateLayoutInputVertical();
        contentLayoutGroup.SetLayoutHorizontal();
        contentLayoutGroup.SetLayoutVertical();

        contentSizeFitter.SetLayoutHorizontal();
        contentSizeFitter.SetLayoutVertical();
    }

    public void AddToContent(Transform transform)
    {
        transform.SetParent(content);
    }

    public void UpdatePos()
    {
        content.anchoredPosition = new Vector2(content.anchoredPosition.x, content.sizeDelta.y / 2f);
    }

    private Vector2 GetCurrentSize() => new(Rect.sizeDelta.x, StartHeight + (IsOpen ? content.sizeDelta.y : 0));

    public void Toggle() => Toggle(false);

    public void Toggle(bool instant)
    {
        Set(!IsOpen, instant);
    }

    public void Set(bool enable, bool instant = false)
    {
        Rebuild();
        UpdatePos();

        IsOpen = enable;

        button.DOKill();
        Color buttonColor = IsOpen ? buttonOpenColor : _buttonCloseColor;

        if (instant)
        {
            button.color = buttonColor;
        }
        else
        {
            button.DOColor(buttonColor, 0.1f).SetUpdate(true);

            if (enable)
            {
                RuntimeManager.PlayOneShot(expandSfx);
            }
            else
            {
                RuntimeManager.PlayOneShot(collapseSfx);
            }
        }

        Rect.DOKill();
        arrow.DOKill();

        Vector2 size = GetCurrentSize();

        // OPEN
        if (IsOpen)
        {
            Vector3 arrowRot = Vector3.zero;

            if (instant)
            {
                Rect.sizeDelta = size;
                contentGroup.blocksRaycasts = true;
                CraftingUI.UpdateCurrentCategoryNavigation();
                arrow.eulerAngles = arrowRot;
            }
            else
            {
                Rect.DOSizeDelta(size, tweenDuration).SetUpdate(true).SetEase(tweenEase).onComplete = () =>
                {
                    contentGroup.blocksRaycasts = true;
                    CraftingUI.UpdateCurrentCategoryNavigation();
                };

                arrow.DORotate(arrowRot, tweenDuration).SetUpdate(true).SetEase(tweenEase);
            }
        }
        // CLOSE
        else
        {
            Vector3 arrowRot = new(0, 0, 90);

            if (instant)
            {
                Rect.sizeDelta = size;
                arrow.eulerAngles = arrowRot;
            }
            else
            {
                Rect.DOSizeDelta(size, tweenDuration).SetUpdate(true).SetEase(tweenEase);

                arrow.DORotate(arrowRot, tweenDuration).SetUpdate(true).SetEase(tweenEase);
            }

            contentGroup.blocksRaycasts = false;
            CraftingUI.UpdateCurrentCategoryNavigation();
        }
    }
}
