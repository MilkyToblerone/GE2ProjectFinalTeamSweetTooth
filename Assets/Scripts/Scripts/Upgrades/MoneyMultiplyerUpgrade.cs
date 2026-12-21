using UnityEngine;
using TMPro;
public class MoneyMultiplyerUpgrade : Upgradeable
{
    public TextMeshProUGUI MoneyMulti;
    public override void Upgrade()
    {
        if (GameManager.Instance.SpendMoney(cost))
        {
            GameManager.Instance.multi++;
            currentUpgradeStep++;
            cost += currentUpgradeStep * 200;
            CheckToCloseUpgrade();
            UpdateText();
        }


    }
    public override void UpdateText()
    {
        base.UpdateText();
        MoneyMulti.text = "Money Multiplier: " + GameManager.Instance.multi + "x";
    }
}
