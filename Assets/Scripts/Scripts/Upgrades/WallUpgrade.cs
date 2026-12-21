using UnityEngine;

public class WallUpgrade : Upgradeable
{
    public GameObject walls;
    public override void Upgrade()
    {
        if (GameManager.Instance.SpendMoney(cost))
        {
            walls.SetActive(true);
            currentUpgradeStep++;
            CheckToCloseUpgrade();
        }

    }
}
