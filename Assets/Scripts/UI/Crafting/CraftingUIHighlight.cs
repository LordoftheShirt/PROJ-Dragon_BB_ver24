using Coffee.UIEffects;
using DG.Tweening;
using UnityEngine;

public class CraftingUIHighlight : MonoBehaviour
{
    [SerializeField] private UIEffect uiEffect;

    private void OnEnable()
    {
        uiEffect.transitionRotation = 90;
        uiEffect.DOTransitionRotation(90 + 180, 1.5f).SetUpdate(true).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Restart);

        /*
        uiEffect.samplingScale = 2;
        uiEffect.DOSamplingScale(3, 1f).SetUpdate(true).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        */
    }

    private void OnDisable()
    {
        uiEffect.DOKill();
    }
}
