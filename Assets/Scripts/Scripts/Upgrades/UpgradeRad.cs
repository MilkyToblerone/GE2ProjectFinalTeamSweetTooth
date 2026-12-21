using UnityEngine;
using TMPro;

public class UpgradeRad : Upgradeable
{
    public TerrainBrush terrainBrush;
    public ObjectGrabber objectGrabber;
    public TextMeshProUGUI mainText;
    public float upgradeAmount = 1f;
    public override void Upgrade()
    {
        if (GameManager.Instance.SpendMoney(cost))
        {
            terrainBrush.radius += upgradeAmount;
            objectGrabber.throwSpeed += upgradeAmount * 3;
            currentUpgradeStep++;
            cost += currentUpgradeStep * 60;
            CheckToCloseUpgrade();
            UpdateText();
        }


    }
    public override void UpdateText()
    {
        base.UpdateText();
        mainText.text = "Strength Level : " + terrainBrush.radius;
    }
}
