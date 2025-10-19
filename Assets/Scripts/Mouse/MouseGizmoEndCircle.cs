using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseGizmoEndCircle : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public GameObject circleMarker;

    private void Start()
    {
        circleMarker.gameObject.SetActive(true);
    }
    void Update()
    {
        if (lineRenderer.positionCount > 0)
        {
            Vector3 endPos = lineRenderer.GetPosition(lineRenderer.positionCount - 1);
            Vector3 prevPos = lineRenderer.GetPosition(lineRenderer.positionCount - 2);
            circleMarker.transform.position = endPos;
            // Face the direction of the last segment (billboarding approximation)
            Vector3 lookTarget = circleMarker.transform.position + circleMarker.transform.forward;
            circleMarker.transform.LookAt(lookTarget, Vector3.up);

        }
    }

}
