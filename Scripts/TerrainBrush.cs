using UnityEngine;
public class TerrainBrush : MonoBehaviour
{
    [SerializeField] private MarchingCubes terrain;
    [SerializeField] private float radius = 2f;
    [SerializeField] private float range = 50f;
    [SerializeField] private ObjectGrabber grabber;
    public LayerMask layerMask;

    void Update()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        if (grabber != null && grabber.BlocksClicks)
            return;

        bool dig = Input.GetMouseButtonDown(0);
        bool add = Input.GetMouseButtonDown(1);

        if (!dig && !add)
            return;

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, range, layerMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.GetComponentInParent<MarchingCubes>() == terrain)
                terrain.ChangeGround(add, radius, hit.point);
        }
    }
}
