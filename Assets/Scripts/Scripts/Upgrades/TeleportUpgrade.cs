using UnityEngine;

public class TeleportUpgrade : Upgradeable
{
    public TeleportManager teleportManager;
    public override void Upgrade()
    {
        if (GameManager.Instance.SpendMoney(cost))
        {
            teleportManager.isTeleportUnlocked = true;
            currentUpgradeStep++;
            CheckToCloseUpgrade();
        }

    }
    
}
