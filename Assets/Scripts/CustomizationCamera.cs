using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomizationCamera : MonoBehaviour
{
    public Transform[] positions;
    public int currentPositionIndex;
    public int lerpSpeed= 1;

    public void SetPosition(int index)
    {
        currentPositionIndex = index;
    }

    void MoveToPosition()
    {
        transform.position = Vector3.Lerp(transform.position, positions[currentPositionIndex].position,lerpSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Lerp(transform.rotation, positions[currentPositionIndex].rotation, lerpSpeed * Time.deltaTime);
    }

    private void LateUpdate()
    {
        MoveToPosition();
    }
}
