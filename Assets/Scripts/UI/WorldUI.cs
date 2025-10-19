using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class WorldUI : MonoBehaviour
{
    public virtual void LateUpdate()
    {
        if (transform != null)
        {
            transform.forward = Camera.main.transform.forward;
        }
    }
}
