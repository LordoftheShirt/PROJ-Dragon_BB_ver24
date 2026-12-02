using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectOnMouse : MonoBehaviour, IPointerMoveHandler
{
    private Selectable _selectable;

    private void Awake()
    {
        _selectable = GetComponent<Selectable>();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (EventSystem.current == null || EventSystem.current.currentSelectedGameObject == _selectable.gameObject) return;

        _selectable.Select();
    }
}
