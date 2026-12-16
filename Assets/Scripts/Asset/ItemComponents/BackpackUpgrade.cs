using UnityEngine;

public class BackpackUpgrade : ItemUpgrade
{
    [SerializeField] private int[] newMaxSizes;

    public override void ApplyUpgrade(PlayerUpgrades player)
    {
        int i = 0;
        foreach (Item item in ReferenceManager.Instance.items)
        {
            item.SetMaxStackSize(newMaxSizes[i]);
            i++;
        }
    }
}

