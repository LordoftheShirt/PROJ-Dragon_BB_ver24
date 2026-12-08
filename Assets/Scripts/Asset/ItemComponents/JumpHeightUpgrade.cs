using UnityEngine;

public class JumpHeightUpgrade : ItemUpgrade
{
    [SerializeField] private float boost;

    public override void ApplyUpgrade(PlayerUpgrades player)
    {
        player.JumpHeightBoost += boost;
    }
}
