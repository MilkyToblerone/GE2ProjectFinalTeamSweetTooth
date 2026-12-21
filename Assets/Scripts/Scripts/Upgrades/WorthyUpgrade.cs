using UnityEngine;

public class WorthyUpgrade : Upgradeable
{
    public SellHole sellHole;
    public override void Upgrade()
    {
        if (GameManager.Instance.SpendMoney(cost))
        {
            sellHole.isWorthy = true;
            currentUpgradeStep++;
            CheckToCloseUpgrade();
        }

    }
}
