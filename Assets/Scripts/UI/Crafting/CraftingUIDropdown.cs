using DG.Tweening;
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

    public bool IsOpen { get; set; } = false;

    public RectTransform Content => content;

    public Selectable Selectable => selectable;

    private RectTransform _rect;
    private float _startHeight;

    [SerializeField] private TMP_Text nameText;
    [SerializeField] private RectTransform arrow;

    [Space]
    [SerializeField] private RectTransform content;
    [SerializeField] private CanvasGroup contentGroup;

    [Header("Button")]
    [SerializeField] private Image button;
    [SerializeField] private Color buttonOpenColor;
    private Color _buttonCloseColor;

    [Header("Tween")]
    [SerializeField] private float tweenDuration = 0.3f;
    [SerializeField] private Ease tweenEase;

    [Header("Selectable")]
    [SerializeField] private Selectable selectable;
    private CraftingUI _craftingUI;

    private void Awake()
    {
        _rect = transform as RectTransform;
        _startHeight = _rect.sizeDelta.y;

        contentGroup.blocksRaycasts = false;

        _buttonCloseColor = button.color;

        _craftingUI = GetComponentInParent<CraftingUI>(true);
    }

    private void OnEnable()
    {
        UpdatePos();
        StartCoroutine(DelayUpdatePos());
    }

    private IEnumerator DelayUpdatePos()
    {
        yield return new WaitForEndOfFrame();
        UpdatePos();
    }

    public void AddToContent(Transform transform)
    {
        transform.SetParent(content);
    }

    public void UpdatePos()
    {
        content.anchoredPosition = new Vector2(content.anchoredPosition.x, content.sizeDelta.y / 2f);
    }

    public void Toggle()
    {
        IsOpen = !IsOpen;

        button.DOKill();
        button.DOColor(IsOpen ? buttonOpenColor : _buttonCloseColor, 0.1f).SetUpdate(true);

        _rect.DOKill();

        // OPEN
        if (IsOpen)
        {
            _rect.DOSizeDelta(new Vector2(_rect.sizeDelta.x, _startHeight + content.sizeDelta.y), tweenDuration).SetUpdate(true).SetEase(tweenEase).onComplete = () =>
            {
                contentGroup.blocksRaycasts = true;
                _craftingUI.UpdateCurrentCategoryNavigation();
            };

            arrow.DORotate(Vector3.zero, tweenDuration).SetUpdate(true).SetEase(tweenEase);
        }
        // CLOSE
        else
        {
            _rect.DOSizeDelta(new Vector2(_rect.sizeDelta.x, _startHeight), tweenDuration).SetUpdate(true).SetEase(tweenEase);

            arrow.DORotate(new Vector3(0, 0, 90), tweenDuration).SetUpdate(true).SetEase(tweenEase);

            contentGroup.blocksRaycasts = false;
            _craftingUI.UpdateCurrentCategoryNavigation();
        }
    }
}
