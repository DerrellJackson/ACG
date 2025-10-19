using UnityEngine;

public class MouseGizmoTracker : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public Transform originPoint; // Usually under the player
    public float maxLength = 0.5f;
    public LayerMask groundLayer; // Layer to raycast against

    private void Start()
    {
        lineRenderer.endColor = Color.white;
        lineRenderer.startColor = Color.yellow;
        lineRenderer.startWidth = 0.001f;
        lineRenderer.endWidth = 0.06f;
    }
    void Update()
    {

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Vector3 targetPoint;

        // Raycast to ground
        if (Physics.Raycast(ray, out RaycastHit hit, 20f, groundLayer))
        {
            targetPoint = hit.point;
        }
        else
        {
            // Fallback: project ray to a plane at y = originPoint.y
            Plane groundPlane = new Plane(Vector3.up, originPoint.position);
            groundPlane.Raycast(ray, out float enter);
            targetPoint = ray.GetPoint(enter);
        }

        // Direction and clamped distance
        Vector3 direction = (targetPoint - originPoint.position).normalized;
        float distance = Vector3.Distance(originPoint.position, targetPoint);
        float clampedDistance = Mathf.Min(distance, maxLength);

        Vector3 endPoint = originPoint.position + direction * clampedDistance;

        // Set line positions
        lineRenderer.SetPosition(0, originPoint.position);
        lineRenderer.SetPosition(1, endPoint);

    }
}