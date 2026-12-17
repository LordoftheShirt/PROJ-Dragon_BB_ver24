using Coffee.UIEffects;
using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AdditionalButtonPrompt : StaticInstance<AdditionalButtonPrompt>
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private UIEffect uiEffect;

    [Space]
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text text;

    [Space]
    [SerializeField] private float fadeTime = 1;

    [Header("Annoyance thingy")]
    [SerializeField] private float timeUntilAnnoyance1 = 10;
    [SerializeField] private float timeUntilAnnoyance2 = 30;

    private Coroutine _coroutine;
    private Tween _uiEffectTween;

    protected override void Awake()
    {
        base.Awake();

        canvasGroup.alpha = 0;
    }

    public static void Appear(Sprite icon, string text, bool beAnnoying = false)
    {
        if (Instance != null) Instance.AppearLocal(icon, text, beAnnoying);
    }
    private void AppearLocal(Sprite icon, string text, bool beAnnoying = false)
    {
        this.icon.sprite = icon;
        // wtf is this syntax
        this.text.text = text;

        if (_coroutine != null) StopCoroutine(_coroutine);

        transform.DOKill();
        transform.localScale = Vector2.one;

        canvasGroup.DOKill();
        canvasGroup.alpha = 0;
        canvasGroup.DOFade(1, fadeTime);

        uiEffect.DOKill();
        uiEffect.transitionRate = 0;
        _uiEffectTween = uiEffect.DOTransitionRate(1, 4f).SetEase(Ease.InOutCirc).SetDelay(2f).SetLoops(-1, LoopType.Restart);

        if (beAnnoying) _coroutine = StartCoroutine(AnnoyanceCoroutine());
    }

    public static void Disappear()
    {
        if (Instance != null) Instance.DisappearLocal();
    }
    private void DisappearLocal()
    {
        if (_coroutine != null) StopCoroutine(_coroutine);

        canvasGroup.DOKill();
        canvasGroup.DOFade(0, fadeTime);

        if (_uiEffectTween != null)
        {
            _uiEffectTween.SetLoops(0);
            _uiEffectTween = null;
        }

        transform.DOKill();
        transform.DOScale(1, fadeTime).SetEase(Ease.OutExpo);
        transform.DORotate(Vector3.zero, fadeTime).SetEase(Ease.OutExpo);
    }

    private IEnumerator AnnoyanceCoroutine()
    {
        yield return new WaitForSeconds(timeUntilAnnoyance1);

        DoAnnoyance1();

        yield return new WaitForSeconds(timeUntilAnnoyance2);

        DoAnnoyance2();
    }

    private void DoAnnoyance1()
    {
        transform.DOScale(1.25f, 0.5f).SetEase(Ease.InSine).SetLoops(-1, LoopType.Yoyo);
    }

    private void DoAnnoyance2()
    {
        transform.DORotate(new Vector3(0, 0, 5), 0.5f).SetEase(Ease.InOutSine).onComplete = () =>
        {
            transform.DORotate(new Vector3(0, 0, -5), 1f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        };
    }
}
