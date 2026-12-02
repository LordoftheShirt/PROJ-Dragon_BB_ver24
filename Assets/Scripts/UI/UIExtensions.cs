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
}
