using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public static class UIExtensions
{
    public static void SetNavigationUp(this Selectable selectable, Selectable up, bool bothWays = false)
    {
        Navigation nav = selectable.navigation;
        nav.selectOnUp = up;
        selectable.navigation = nav;

        if (bothWays)
        {
            nav = up.navigation;
            nav.selectOnDown = selectable;
            up.navigation = nav;
        }
    }

    public static void SetNavigationDown(this Selectable selectable, Selectable down, bool bothWays = false)
    {
        Navigation nav = selectable.navigation;
        nav.selectOnDown = down;
        selectable.navigation = nav;

        if (bothWays)
        {
            nav = down.navigation;
            nav.selectOnUp = selectable;
            down.navigation = nav;
        }
    }

    public static void SetNavigationLeft(this Selectable selectable, Selectable left, bool bothWays = false)
    {
        Navigation nav = selectable.navigation;
        nav.selectOnLeft = left;
        selectable.navigation = nav;

        if (bothWays)
        {
            nav = left.navigation;
            nav.selectOnRight = selectable;
            left.navigation = nav;
        }
    }

    public static void SetNavigationRight(this Selectable selectable, Selectable right, bool bothWays = false)
    {
        Navigation nav = selectable.navigation;
        nav.selectOnRight = right;
        selectable.navigation = nav;

        if (bothWays)
        {
            nav = right.navigation;
            nav.selectOnLeft = selectable;
            right.navigation = nav;
        }
    }

    // Source: https://discussions.unity.com/t/how-to-position-scrollrect-to-another-item/550676/64
    private static readonly Vector3[] _corners = new Vector3[4];

    /// <summary>
    /// Transform the bounds of the current rect transform to the space of another transform.
    /// </summary>
    /// <param name="source">The rect to transform</param>
    /// <param name="target">The target space to transform to</param>
    /// <returns>The transformed bounds</returns>
    public static Bounds TransformBoundsTo(this RectTransform source, Transform target)
    {
        // Based on code in ScrollRect's internal GetBounds and InternalGetBounds methods
        var bounds = new Bounds();
        if (source != null)
        {
            source.GetWorldCorners(_corners);

            var vMin = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            var vMax = new Vector3(float.MinValue, float.MinValue, float.MinValue);

            var matrix = target.worldToLocalMatrix;
            for (int j = 0; j < 4; j++)
            {
                Vector3 v = matrix.MultiplyPoint3x4(_corners[j]);
                vMin = Vector3.Min(v, vMin);
                vMax = Vector3.Max(v, vMax);
            }

            bounds = new Bounds(vMin, Vector3.zero);
            bounds.Encapsulate(vMax);
        }
        return bounds;
    }

    /// <summary>
    /// Normalize a distance to be used in verticalNormalizedPosition or horizontalNormalizedPosition.
    /// </summary>
    /// <param name="axis">Scroll axis, 0 = horizontal, 1 = vertical</param>
    /// <param name="distance">The distance in the scroll rect's view's coordiante space</param>
    /// <returns>The normalized scoll distance</returns>
    public static float NormalizeScrollDistance(this ScrollRect scrollRect, int axis, float distance)
    {
        // Based on code in ScrollRect's internal SetNormalizedPosition method
        var viewport = scrollRect.viewport;
        var viewRect = viewport != null ? viewport : scrollRect.GetComponent<RectTransform>();
        var viewBounds = new Bounds(viewRect.rect.center, viewRect.rect.size);

        var content = scrollRect.content;
        var contentBounds = content != null ? content.TransformBoundsTo(viewRect) : new Bounds();

        var hiddenLength = contentBounds.size[axis] - viewBounds.size[axis];
        return distance / hiddenLength;
    }

    public static float GetVerticalNormalizedScrollToCenterPos(this ScrollRect scrollRect, RectTransform target, bool clamp = true)
    {
        // The scroll rect's view's space is used to calculate scroll position
        var view = scrollRect.viewport != null ? scrollRect.viewport : scrollRect.GetComponent<RectTransform>();

        // Calcualte the scroll offset in the view's space
        var viewRect = view.rect;
        var elementBounds = target.TransformBoundsTo(view);
        var offset = viewRect.center.y - elementBounds.center.y;

        // Normalize and apply the calculated offset
        float y = scrollRect.verticalNormalizedPosition - scrollRect.NormalizeScrollDistance(1, offset);

        if (clamp)
        {
            return Mathf.Clamp01(y);
        }
        else
        {
            return y;
        }
    }

    /// <summary>
    /// Scroll the target element to the vertical center of the scroll rect's viewport.
    /// Assumes the target element is part of the scroll rect's contents.
    /// </summary>
    /// <param name="scrollRect">Scroll rect to scroll</param>
    /// <param name="target">Element of the scroll rect's content to center vertically</param>
    public static void ScrollToCenter(this ScrollRect scrollRect, RectTransform target)
    {
        scrollRect.verticalNormalizedPosition = scrollRect.GetVerticalNormalizedScrollToCenterPos(target);
    }

    public static Tweener DOScrollToCenter(this ScrollRect scrollRect, RectTransform target, float duration, bool snapping = false)
    {
        return scrollRect.DOVerticalNormalizedPos(scrollRect.GetVerticalNormalizedScrollToCenterPos(target), duration, snapping);
    }
}
