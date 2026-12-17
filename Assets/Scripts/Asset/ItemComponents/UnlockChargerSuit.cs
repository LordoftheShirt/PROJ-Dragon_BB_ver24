using UnityEngine;

public class UnlockChargerSuit : ItemUpgrade
{
    public override void ApplyUpgrade(PlayerUpgrades player)
    {
        ForceFieldFadeIn.Instance.TurnOffColliders();
    }
}