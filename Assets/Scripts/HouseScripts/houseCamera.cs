using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class houseCamera : NetworkBehaviour
{
    [Header("Detection Settings")]
    public float detectionRadius = 5f;
    public LayerMask playerLayer;

    [Header("Camera to Activate")]
    public Camera targetCamera;

    private Camera localMainCamera;
    private bool isLocalPlayerInside = false;

    void Start()
    {
        localMainCamera = Camera.main;
    }

    void Update()
    {
        // Only run on local client
        if (localMainCamera == null || targetCamera == null) return;

        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius, playerLayer);

        bool foundLocalPlayer = false;

        foreach (var hit in hits)
        {
            var netObj = hit.GetComponent<NetworkObject>();
            if (netObj != null && netObj.HasInputAuthority)
            {
                foundLocalPlayer = true;
                break;
            }
        }

        if (foundLocalPlayer && !isLocalPlayerInside)
        {
            SwitchToTargetCamera();
        }
        else if (!foundLocalPlayer && isLocalPlayerInside)
        {
            SwitchToMainCamera();
        }

        isLocalPlayerInside = foundLocalPlayer;
    }

    void SwitchToTargetCamera()
    {
        localMainCamera.enabled = false;
        targetCamera.enabled = true;
    }

    void SwitchToMainCamera()
    {
        localMainCamera.enabled = true;
        targetCamera.enabled = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }

}
