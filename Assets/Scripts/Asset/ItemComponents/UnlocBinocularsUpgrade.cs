using UnityEngine;

public class UnlockBinocularsUpgrade : ItemUpgrade
{
    public override void ApplyUpgrade(PlayerUpgrades player)
    {
        ReferenceManager.Instance.playerCameraModifier.GetComponent<BinocularOpen>().Unlock();
    }
}
