using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectOnMouse : MonoBehaviour, IPointerEnterHandler, IPointerMoveHandler
{
    private Selectable _selectable;

    private void Awake()
    {
        _selectable = GetComponent<Selectable>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (UIHighlighter.UsingNavigation) return;
        Select();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        Select();
    }

    private void Select()
    {
        if (EventSystem.current == null || EventSystem.current.currentSelectedGameObject == _selectable.gameObject) return;

        _selectable.Select();
    }
}