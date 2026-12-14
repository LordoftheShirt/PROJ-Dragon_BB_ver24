using UnityEngine;

public class IncreaseMiniMapSizeUpgrade : ItemUpgrade
{    
    public override void ApplyUpgrade(PlayerUpgrades player)
    {
        if(!ReferenceManager.Instance.mapManager.GetIsFullSize())
            ReferenceManager.Instance.mapManager.SetFullSize(true);
    }
}
