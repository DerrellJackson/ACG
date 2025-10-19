using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WorldUIImage : WorldUI
{
    public CanvasGroup cg;
    public Image img;
    public Vector3 offset;
    public Vector2 visibleRange;

    [HideInInspector] public Transform target;

    public void Init(Sprite image, Transform tgt)
    {
        target = tgt;
        img.sprite = image;
    }

    public void Init(Sprite image, Transform tgt, Vector3 offset)
    {
        Init(image, tgt);
        this.offset = offset;
    }

    public override void LateUpdate()
    {
        base.LateUpdate();
        if (target)
        {
            Vector3 o = Shader.GetGlobalVector("_WorldOrigin");
            Vector3 p = target.position + offset;
            float x = p.x;
            float z = p.z;
            p -= o;
            p.y += p.z * p.z * ResourcesManager.instance.shaderCurvature;
            p.x = x;
            p.z = z;
            transform.position = p;
            cg.alpha = Mathf.InverseLerp(visibleRange.y, visibleRange.x, Mathf.Abs(o.z - p.z));
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
