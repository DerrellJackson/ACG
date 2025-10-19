using UnityEngine;

public class Door : MonoBehaviour
{
    [Header("References")]
    public Transform doorModel; // Assign in inspector

    [Header("Rotation Settings")]
    public Vector3 localOpenEuler = new Vector3(0, 90, 0);
    public float rotationSpeed = 5f;

    [Header("Detection Settings")]
    public float detectionRadius = 3f;
    public Vector3 detectionOffset = Vector3.zero;
    public LayerMask playerLayer;

    [Header("Lock Settings")]
    public bool isLocked = false;
    public float jiggleAmount = 5f;
    public float jiggleSpeed = 10f;

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private Quaternion targetRotation;
    private bool isPlayerNearby = false;
    private float jiggleTimer = 0f;

    void Start()
    {
        closedRotation = doorModel.localRotation;
        openRotation = Quaternion.Euler(localOpenEuler);
        targetRotation = closedRotation;
    }

    void Update()
    {
        DetectPlayers();

        if (isPlayerNearby)
        {
            targetRotation = isLocked ? JiggleRotation() : openRotation;
        }
        else
        {
            targetRotation = closedRotation;
        }

        doorModel.localRotation = Quaternion.Slerp(doorModel.localRotation, targetRotation, Time.deltaTime * rotationSpeed);
    }

    void DetectPlayers()
    {
        Vector3 sphereCenter = transform.TransformPoint(detectionOffset);
        Collider[] hits = Physics.OverlapSphere(sphereCenter, detectionRadius, playerLayer);
        isPlayerNearby = hits.Length > 0;
        if (!isPlayerNearby) jiggleTimer = 0f;
    }

    Quaternion JiggleRotation()
    {
        jiggleTimer += Time.deltaTime * jiggleSpeed;
        float offset = Mathf.Sin(jiggleTimer) * jiggleAmount;
        Vector3 jiggleEuler = closedRotation.eulerAngles + new Vector3(0, offset, 0);
        return Quaternion.Euler(jiggleEuler);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 sphereCenter = transform.TransformPoint(detectionOffset);
        Gizmos.DrawWireSphere(sphereCenter, detectionRadius);
    }
}