using UnityEngine;
using TMPro;

public class UpgradeRange : Upgradeable
{
    public TerrainBrush terrainBrush;
    public InteractManager interactManager;
    
    public TextMeshProUGUI mainText;
    public float upgradeAmount = 3f;
    public override void Upgrade()
    {
        if (GameManager.Instance.SpendMoney(cost))
        {
            terrainBrush.range += upgradeAmount;
            interactManager.interactRange += upgradeAmount;
            currentUpgradeStep++;
            cost += currentUpgradeStep * 40;
            CheckToCloseUpgrade();
            UpdateText();
        }


    }
    public override void UpdateText()
    {
        base.UpdateText();
        mainText.text = "Range : " + interactManager.interactRange;
    }
}
