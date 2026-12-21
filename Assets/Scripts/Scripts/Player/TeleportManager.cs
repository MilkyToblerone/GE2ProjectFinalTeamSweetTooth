using System;
using UnityEngine;

public class TeleportManager : MonoBehaviour
{
    public bool isTeleportUnlocked = false;
    [SerializeField] private KeyCode teleportKey = KeyCode.Q;
    public Transform spawnPoint;
    void Update()
    {
        if (Input.GetKeyDown(teleportKey))
        {
            TryTeleport();
        }
    }

    private void TryTeleport()
    {
        if (!isTeleportUnlocked) return;
        GetComponent<CharacterController>().enabled = false;
        transform.position = spawnPoint.position;
        GetComponent<CharacterController>().enabled = true;
    }
}
