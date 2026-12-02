using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Third Person Settings")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 targetOffset;
    [SerializeField] private float distance;
    [SerializeField] private InputAction cameraAction;
    [SerializeField] private float cameraSensitivity = 0.1f;
    [Range(-90, 0)]
    [SerializeField] private float minPitch;
    [Range(0, 90)]
    [SerializeField] private float maxPitch;

    private Vector2 cameraInput;
    private float cameraYaw, cameraPitch;

    [Header("Camera Collision")]
    [SerializeField] private float cameraRadius = 0.25f;
    [SerializeField] private float minDistance = 0.5f;
    [SerializeField] private LayerMask collisionLayers;

    private bool paused = false;
    public void SetPaused(bool state) { paused = state; }

    void OnEnable() { cameraAction.Enable(); }
    void OnDisable() { cameraAction.Disable(); }

    void Update() { cameraInput = cameraAction.ReadValue<Vector2>(); }

    void LateUpdate()
    {
        if (paused) return;

        cameraYaw -= cameraInput.x * cameraSensitivity;
        cameraPitch -= cameraInput.y * cameraSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(cameraPitch, cameraYaw, 0);
        Vector3 targetPosition = target.position + targetOffset;
        Vector3 direction = -(rotation * Vector3.forward);

        float adjustedDistance = distance;

        if (Physics.SphereCast(targetPosition, cameraRadius, direction, out RaycastHit hit, distance, collisionLayers, QueryTriggerInteraction.Ignore))
            adjustedDistance = Mathf.Clamp(hit.distance, minDistance, distance);

        transform.position = targetPosition + direction * adjustedDistance;
        transform.LookAt(targetPosition);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, cameraRadius);

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, target.position + targetOffset);
    }
}
