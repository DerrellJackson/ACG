using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShaderConfiguration : MonoBehaviour
{
    public Color fogColor;
    public float fogStart = 35;
    public float fogEnd = 120;
    public float curvature = -0.005f;

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable()
    {
        Shader.EnableKeyword("_ENABLE_CURVATURE");
        Shader.SetGlobalVector("_WorldOrigin", Vector3.zero);
        Shader.SetGlobalColor("_FogColor", fogColor);
        Shader.SetGlobalFloat("_FogStart", fogStart);
        Shader.SetGlobalFloat("_FogEnd", fogEnd);
        Shader.SetGlobalFloat("_Curvature", curvature);
    }

    void OnDisable()
    {
        Shader.DisableKeyword("_ENABLE_CURVATURE");
    }
}
