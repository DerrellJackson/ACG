using UnityEngine;

public class CombatCameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float distance = 6f; // Default starting distance
    [SerializeField] private float height = 2f;
    [SerializeField] private float rotationSpeed = 50f;
    [SerializeField] private Vector2 pitchLimits = new Vector2(-20f, 60f);
    [SerializeField] private float glideSpeed = 5f;

    [Header("Zoom Settings")]
    [SerializeField] private float minZoom = 4f;
    [SerializeField] private float maxZoom = 8f;
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float zoomGlideSpeed = 5f;

    private float targetYaw = 0f;
    private float targetPitch = 20f;
    private float currentYaw = 0f;
    private float currentPitch = 20f;

    private bool isDragging = false;
    private bool hasZoomed = false;
    private float targetDistance;
    private float currentDistance;

    void Update()
    {
        if (target == null || !HasInputAuthority()) return;

        HandleMouseDrag();
        HandleZoom();
        SmoothRotation();
        UpdateCameraPosition();
    }

    void HandleMouseDrag()
    {
        if (Input.GetMouseButtonDown(0)) isDragging = true;
        if (Input.GetMouseButtonUp(0)) isDragging = false;

        if (isDragging)
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            targetYaw += mouseX * rotationSpeed * Time.deltaTime;
            targetPitch -= mouseY * rotationSpeed * Time.deltaTime;
            targetPitch = Mathf.Clamp(targetPitch, pitchLimits.x, pitchLimits.y);
        }
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            if (!hasZoomed)
            {
                // First scroll input: initialize zoom
                targetDistance = distance;
                currentDistance = distance;
                hasZoomed = true;
            }

            targetDistance -= scroll * zoomSpeed;
            targetDistance = Mathf.Clamp(targetDistance, minZoom, maxZoom);
        }

        if (hasZoomed)
        {
            currentDistance = Mathf.Lerp(currentDistance, targetDistance, Time.deltaTime * zoomGlideSpeed);
        }
        else
        {
            currentDistance = distance; // Use default until zoom begins
        }
    }

    void SmoothRotation()
    {
        currentYaw = Mathf.Lerp(currentYaw, targetYaw, Time.deltaTime * glideSpeed);
        currentPitch = Mathf.Lerp(currentPitch, targetPitch, Time.deltaTime * glideSpeed);
    }

    void UpdateCameraPosition()
    {
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -currentDistance);
        Vector3 anchor = target.position + Vector3.up * height;

        transform.position = anchor + offset;
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }

    private bool HasInputAuthority()
    {
        // Replace with your Fusion authority check
        return true;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        targetYaw = newTarget.eulerAngles.y;
        currentYaw = targetYaw;

        // Reset zoom state
        hasZoomed = false;
        targetDistance = 0f;
        currentDistance = 0f;
    }

}