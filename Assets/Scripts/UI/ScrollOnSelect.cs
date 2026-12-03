using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrollOnSelect : MonoBehaviour, ISelectHandler
{
    private ScrollRect _scrollRect;

    public void OnSelect(BaseEventData eventData)
    {
        if (!UIHighlighter.UsingNavigation) return;

        if (_scrollRect == null)
        {
            _scrollRect = GetComponentInParent<ScrollRect>(true);

            if (_scrollRect == null) return;
        }

        //_scrollRect.ScrollToCenter(transform as RectTransform);
        
        _scrollRect.DOKill();
        _scrollRect.DOScrollToCenter(transform as RectTransform, 0.5f).SetUpdate(true).SetEase(Ease.OutExpo);
    }
}
