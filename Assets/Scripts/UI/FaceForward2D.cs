using UnityEngine;
using Fusion;

public class FaceForward2D : NetworkBehaviour
{
    public override void FixedUpdateNetwork()
    {
        if (!HasInputAuthority) return; // Only rotate on local client

        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 camForward = cam.transform.forward;
        transform.forward = camForward;
    }
}