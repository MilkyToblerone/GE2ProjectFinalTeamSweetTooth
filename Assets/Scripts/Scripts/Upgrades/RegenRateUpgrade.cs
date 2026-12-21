using UnityEngine;
using TMPro;
public class RegenRateUpgrade : Upgradeable
{
    public StaminaController staminaController;
    public TextMeshProUGUI RegenRate;
    public float staminaUpgradeAmount = 1.5f;
    public override void Upgrade()
    {
        if (GameManager.Instance.SpendMoney(cost))
        {
            staminaController.regenRate += staminaUpgradeAmount;
            currentUpgradeStep++;
            cost += currentUpgradeStep * 35;
            CheckToCloseUpgrade();
            UpdateText();
        }


    }
    public override void UpdateText()
    {
        base.UpdateText();
        RegenRate.text = "Stamina Regen : " + staminaController.regenRate;
    }
}
