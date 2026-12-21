using TMPro;
using UnityEngine;

public class MaxStaminaUpgrade : Upgradeable
{
    public StaminaController staminaController;
    public TextMeshProUGUI maxStam;
    public int staminaUpgradeAmount = 25;
    public override void Upgrade()
    {
        if (GameManager.Instance.SpendMoney(cost))
        {
            staminaController.maxStamina += staminaUpgradeAmount;
            staminaController.currentStamina += staminaUpgradeAmount;
            currentUpgradeStep++;
            cost += currentUpgradeStep * 15;
            CheckToCloseUpgrade();
            UpdateText();
        }


    }
    public override void UpdateText()
    {
        base.UpdateText();
        maxStam.text = "Max Stamina : " + staminaController.maxStamina;
    }
}
