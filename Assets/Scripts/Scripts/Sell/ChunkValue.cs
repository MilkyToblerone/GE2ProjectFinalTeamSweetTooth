using System.Collections;
using UnityEngine;

public class ChunkValue : MonoBehaviour , IInteractable
{
    public float priceValue;
    private bool isSold;

    public void GiveValue(float side)
    {
        priceValue = Mathf.Round(side*side * 100f) / 100f;
    }

    public void Interact()
    {
        GameManager.Instance.objectGrabber.HandleDrop(GetComponent<Rigidbody>());
        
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
