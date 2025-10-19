using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public static CameraController Instance { get; private set; }

    [SerializeField] private float additionalHeight = 1;
    [SerializeField] private float distance = 6;
    [SerializeField] private FrustumPlanes culling;
    private Camera cam;

    void Awake()
    {
        Instance = this;
        cam = GetComponent<Camera>();
    }

    void Start()
    {
        SetTarget(Map.Instance.GetRegionCenter);
    }

    void OnDestroy()
    {
        Instance = null;
    }
    public static void DisableCamera()
    {
        if (Instance == null) return;

        // Disable the camera component
        if (Instance.cam != null)
            Instance.cam.enabled = false;

        // Disable the script itself
        Instance.enabled = false;
    }
    public static void EnableCamera()
    {
        if (Instance == null) return;

        Instance.enabled = true;
        if (Instance.cam != null)
            Instance.cam.enabled = true;
    }
    public static void SetTarget(Vector3 pos)
    {
        Shader.SetGlobalVector("_WorldOrigin", new Vector3(pos.x, 0, pos.z));
        Instance.transform.position = pos - Instance.transform.forward * Instance.distance + Vector3.up * Instance.additionalHeight;
        Instance.cam.cullingMatrix = Matrix4x4.Frustum(Instance.culling) * Matrix4x4.TRS(Instance.transform.position, Quaternion.Euler(0, 180, 0), Vector3.one);
    }
}
