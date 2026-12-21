using System;
using UnityEngine;

public class Shopkeeper : MonoBehaviour, IInteractable
{
    [SerializeField] GameObject shopScreen;
    private bool shopOpen = false;
    public void Interact()
    {
        if (!GameManager.Instance.objectGrabber.isFull)
        {
            OpenShop();
        }
        OpenShop();
    }

    private void OpenShop()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        shopScreen.SetActive(true);
        shopOpen = true;
    }
    public void CloseShop()
    {
        shopScreen.SetActive(false);
        shopOpen = false;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && shopOpen)
        {
            CloseShop();
        }
    }
}
