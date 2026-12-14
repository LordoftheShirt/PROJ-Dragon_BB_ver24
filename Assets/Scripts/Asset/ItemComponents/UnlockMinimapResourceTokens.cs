using UnityEngine;

public class UnlockMinimapResourceTokens : ItemUpgrade
{
    [SerializeField] private ResourceType[] resources;

    public override void ApplyUpgrade(PlayerUpgrades player)
    {
        ReferenceManager.Instance.mapManager.AddResourcesToShow(resources);
    }
}
