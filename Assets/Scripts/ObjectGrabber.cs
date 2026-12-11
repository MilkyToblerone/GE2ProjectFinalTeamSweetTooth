using UnityEngine;
public class ObjectGrabber : MonoBehaviour
{
    [SerializeField] private KeyCode grabKey = KeyCode.E;
    [SerializeField] private KeyCode sellKey = KeyCode.Q;
    [SerializeField] private float grabRange = 4f;
    [SerializeField] private float holdDistance = 2f;
    [SerializeField] private float followStrength = 15f;
    [SerializeField] private float throwSpeed = 25f;

    int lastThrowFrame = -1;

    private Rigidbody held;
    private Collider heldCollider;
    private Collider playerCollider;
    private bool heldUsedGravity;
    private RigidbodyInterpolation heldInterpolation;

    private float heldExtraDistance;

    public bool BlocksClicks => held != null;
    public LayerMask layerMask;

    void Start()
    {
        playerCollider = GetComponentInParent<CharacterController>();
    }

    void Update()
    {
        if (Input.GetKeyDown(grabKey))
        {
            if (held != null) Release();
            else TryGrab();
        }
        if (held != null && Input.GetKeyDown(sellKey) && Cursor.lockState == CursorLockMode.Locked)
        {
            TrySell();
        }

        if (held != null && Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.Locked)
            Throw();
    }

    private void TrySell()
    {
        held.GetComponent<ChunkValue>().SellDebris();
    }

    void FixedUpdate()
    {
        if (held == null)
            return;

        Vector3 target = transform.position + transform.forward * (holdDistance + heldExtraDistance);
        Vector3 toTarget = target - held.position;
        if (toTarget.magnitude > grabRange)
        {
            Release();
            return;
        }

        SetVelocity(held, toTarget * followStrength);
        held.angularVelocity *= 0.9f;
    }

    private void TryGrab()
    {
        if (!Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, grabRange, layerMask, QueryTriggerInteraction.Ignore))
            return;

        Rigidbody rb = hit.rigidbody;
        if (rb == null || rb.isKinematic)
            return;

        held = rb;
        heldCollider = hit.collider;
        heldUsedGravity = rb.useGravity;
        heldInterpolation = rb.interpolation;
        heldExtraDistance = hit.collider.bounds.extents.magnitude;

        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        if (playerCollider != null)
            Physics.IgnoreCollision(heldCollider, playerCollider, true);
    }

    private void Throw()
    {
        Rigidbody rb = held;
        Release();
        SetVelocity(rb, transform.forward * throwSpeed);
        rb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.VelocityChange);
        lastThrowFrame = Time.frameCount;
    }

    private void Release()
    {
        if (held != null)
        {
            held.useGravity = heldUsedGravity;
            held.interpolation = heldInterpolation;
        }

        if (heldCollider != null && playerCollider != null)
            Physics.IgnoreCollision(heldCollider, playerCollider, false);

        held = null;
        heldCollider = null;
    }
    private static void SetVelocity(Rigidbody rb, Vector3 velocity)
    {
        rb.linearVelocity = velocity;
    }
}
