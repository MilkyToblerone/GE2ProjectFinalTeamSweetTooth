using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class Upgradeable : MonoBehaviour
{
    public TextMeshProUGUI costText;
    public int maxUpgradeSteps;
    public int currentUpgradeStep;
    public float cost;
    public GameObject maxWriting, upgradeButton;
    void Awake()
    {
        UpdateText();
    }
    public abstract void Upgrade();
    public virtual void CheckToCloseUpgrade()
    {
        if (maxUpgradeSteps <= currentUpgradeStep)
        {
            upgradeButton.SetActive(false);
            maxWriting.SetActive(true);
            costText.gameObject.SetActive(false);
        }
    }
    public virtual void UpdateText()
    {
        costText.text = "$ " + cost;
    }

}
