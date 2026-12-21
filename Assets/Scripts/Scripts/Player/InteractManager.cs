using UnityEngine;

public class InteractManager : MonoBehaviour
{
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private float interactRange = 4f;

    

    void Update()
    {
        if (Input.GetKeyDown(interactKey))
        {
            TryInteract();
        }
    }
    public void TryInteract()
    {
        if (!Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, interactRange, ~0, QueryTriggerInteraction.Ignore))
            return;
        else if (hit.collider.gameObject.GetComponent<IInteractable>() != null)
        {
            hit.collider.gameObject.GetComponent<IInteractable>().Interact();
        }
    }
}
