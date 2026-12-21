using UnityEngine;

public class MuteHole : Upgradeable
{
    public SellHole sellHole;
    public override void Upgrade()
    {
        if (GameManager.Instance.SpendMoney(cost))
        {
            sellHole.isMute = true;
            currentUpgradeStep++;
            CheckToCloseUpgrade();
        }

    }
}
