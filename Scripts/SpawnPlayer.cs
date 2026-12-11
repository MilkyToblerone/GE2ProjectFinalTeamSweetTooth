using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    public GameObject playerPrefab;
    public Transform raycastPoint;
    public GameObject Button;
    
    public void SpawnPlayerButton()
    {
        Ray ray = new Ray(raycastPoint.position, Vector3.down);

        if (Physics.Raycast(ray, out RaycastHit hit, int.MaxValue, ~0))
        {
            GameObject player = Instantiate(playerPrefab, hit.point + new Vector3(0, 0.5f, 0), Quaternion.identity);
            player.GetComponent<FPSController>().cameraTransform = Camera.main.transform;
            Camera.main.transform.parent = player.transform;
            Camera.main.transform.position = player.transform.GetChild(0).transform.position;
            Camera.main.transform.rotation = Quaternion.Euler(Vector3.zero);

            Button.SetActive(false);
        }
    }
}
