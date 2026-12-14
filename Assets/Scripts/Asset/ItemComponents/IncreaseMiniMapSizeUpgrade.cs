using UnityEngine;

public class IncreaseMiniMapSizeUpgrade : ItemUpgrade
{    
    public override void ApplyUpgrade(PlayerUpgrades player)
    {
        ReferenceManager.Instance.mapManager.SetFullSize(true);
    }
}
