using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BugMovement : MonoBehaviour
{
    public Transform centerPoint;  // The center of the circular path
    public float radius = 5f;      // Radius of the circle
    public float speed = 1f;       // Speed of rotation
    public Vector3 axis = Vector3.up; // Axis of rotation (default is Y-axis)

    private float angle;

    void Update()
    {
        angle += speed * Time.deltaTime; // Increment angle over time

        // Calculate new position using sine and cosine
        Vector3 offset = new Vector3(
            Mathf.Cos(angle) * radius,
            0f,
            Mathf.Sin(angle) * radius
        );

        // Rotate offset around the specified axis
        Vector3 rotatedOffset = Quaternion.AngleAxis(angle * Mathf.Rad2Deg, axis) * offset;

        // Set the new position
        transform.position = centerPoint.position + rotatedOffset;
    }
}