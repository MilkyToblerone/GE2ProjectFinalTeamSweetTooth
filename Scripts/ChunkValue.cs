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
        StartCoroutine(DebrisSellerRoutine());
    }

    private IEnumerator DebrisSellerRoutine()
    {
        Vector3 startScale = transform.localScale;
        float startSize = Mathf.Max(startScale.x, startScale.y, startScale.z);
        float size = startSize;

        while (size > 0f)
        {
            size -= Mathf.Max(priceValue, 0.01f) * Time.deltaTime;

            transform.localScale = startScale * Mathf.Max(size / startSize, 0f);
            yield return null;
        }
        if (GameManager.Instance != null)
            GameManager.Instance.AddMoney(priceValue);
        else
            Debug.LogWarning("No GameManager in the scene, money was not added.");

        Destroy(gameObject);
    }

}
