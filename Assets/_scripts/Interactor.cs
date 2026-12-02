using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{
    [SerializeField] private float range;
    [SerializeField] private Vector3 eyeOffset;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private LayerMask obstructionLayer;
    [SerializeField] private InputAction interactAction;
    [SerializeField] private GameObject hint;

    private Collider[] hitBuffer = new Collider[10];
    private Interactable target;
    private bool canInteract = false;

    void OnEnable()
    {
        interactAction.Enable();
    }

    void Update()
    {
        CheckInteractable();

        if (target != null && interactAction.WasPressedThisFrame())
        {
            target.Interact(gameObject);
        }

        if (hint.activeSelf != canInteract)
        {
            hint.SetActive(canInteract);
        }
    }

    private void CheckInteractable()
    {
        Vector3 origin = transform.position + eyeOffset;
        int hitCount = Physics.OverlapSphereNonAlloc(origin, range, hitBuffer, interactableLayer);

        Interactable best = null;
        canInteract = false;
        float closestDistSqrt = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            Collider col = hitBuffer[i];

            Interactable interactable = col.GetComponentInParent<Interactable>();
            if (!interactable || !interactable.IsInteractable)
                continue;

            Vector3 targetPoint = col.bounds.center;
            float dist = (targetPoint - origin).sqrMagnitude;

            if (dist >= closestDistSqrt)
                continue;

            if (Physics.Linecast(origin, targetPoint, out RaycastHit hit, obstructionLayer))
            {
                if (hit.collider != col)
                    continue;
            }

            closestDistSqrt = dist;
            best = interactable;
            canInteract = true;
        }

        UpdateFocus(best);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + eyeOffset, range);
    }

    private void UpdateFocus(Interactable interactable)
    {
        if (target == interactable)
            return;

        target?.OnLoseFocus();
        target = interactable;
        target?.OnFocus();
    }
}
