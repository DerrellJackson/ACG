using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BugMainMovement : Entity
{
    public float moveSpeed = 3f;           // Speed of movement
    public float changeDirectionInterval = 2f; // Time between direction changes

    private Vector3 moveDirection;
    private float timer;

    public LayerMask groundLayers;         // Assign ground layers in Inspector
    public float groundCheckDistance = 1.5f;   // Distance to check for ground below
    private bool returningToGround = false;

    public override void Spawned()
    {
        ChooseNewDirection();
    }

    public override void FixedUpdateNetwork()
    {
        if (returningToGround)
        {
            ReverseDirection();
            returningToGround = false;
        }
        else
        {
            MoveRandomly();

            if (!IsOnGround())
            {
                returningToGround = true;
            }
        }
        // Update timer
        timer += Time.deltaTime;
        if (timer >= changeDirectionInterval)
        {
            ChooseNewDirection();
            timer = 0f;
        }
    }

    void MoveRandomly()
    {
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);
    }

    void ChooseNewDirection()
    {
        // Random direction on XZ plane
        float x = Random.Range(-1f, 1f);
        float z = Random.Range(-1f, 1f);
        moveDirection = new Vector3(x, 0f, z).normalized;
    }

    bool IsOnGround()
    {
        Ray ray = new Ray(transform.position + Vector3.up * 0.5f, Vector3.down);
        return Physics.Raycast(ray, groundCheckDistance, groundLayers);
    }

    void ReverseDirection()
    {
        // Flip the direction to head back
        moveDirection = -moveDirection;

        // Optional: Slight randomization to avoid getting stuck
        moveDirection += new Vector3(Random.Range(-0.2f, 0.2f), 0f, Random.Range(-0.2f, 0.2f));
        moveDirection = moveDirection.normalized;
    }
}

