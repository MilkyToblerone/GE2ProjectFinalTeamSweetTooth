using System.Collections;
using UnityEngine;

public class ChunkValue : MonoBehaviour
{
    public float priceValue;
    private bool isSold;

    public void GiveValue(float side)
    {
        priceValue = Mathf.Round(side*side * 100f) / 100f;
    }

    public void SellDebris()
    {
        if (isSold)
            return;

        isSold = true;
        if (GameManager.Instance != null)
            GameManager.Instance.AddMoney(priceValue);
        Destroy(gameObject);
    }

}
