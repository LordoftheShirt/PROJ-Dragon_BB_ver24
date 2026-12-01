using QuickOutline;
using UnityEngine;

public abstract class InteractableOutline : MonoBehaviour
{
    private Outline _outline;
    private bool _cachedOutline;

    public virtual void Select()
    {
        if (!HasCacheOutline()) return;

        _outline.enabled = true;
    }

    public virtual void Deselect()
    {
        if (!HasCacheOutline()) return;

        _outline.enabled = false;
    }

    private bool HasCacheOutline()
    {
        if (_outline != null) return true;

        if (_cachedOutline) return false;

        _cachedOutline = true;

        _outline = GetComponent<Outline>();

        return _outline != null;
    }
}
