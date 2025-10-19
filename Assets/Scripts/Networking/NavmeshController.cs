using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Windows;
//using static UnityEditor.PlayerSettings;

public class NavmeshController : NetworkTRSP
{
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask iceLayer;
    [SerializeField] private LayerMask waterLayer;
    public void SetMovementSpeed(float speed) => movementSpeed = speed;
    public void SetGroundLayer(LayerMask layer) => groundLayer = layer;
    [Networked] public bool IsSwimming { get; set; }
    [Networked] public bool IsClimbingFromSwim { get; set; }
    [Networked] public bool IsClimbingFromGround { get; set; }
    bool oHit = false;
    [HideInInspector]public bool movementEnabled = true;
    [Networked] public float VerticalVelocity { get; set; }
    [Networked] public bool IsJumping { get; set; }

    [SerializeField] private float gravity = -9.81f;
    [Networked] Angle MoveDirection { get; set; }
    [Networked] float Velocity { get; set; }
    public float Speed => Velocity;
    Tick _initial;
    public override void FixedUpdateNetwork()
    {
        //if (IsSwimming)
        //    return;

        Vector3 position = State.Position;
        float groundY = GetGroundHeight();
        float waterY = GetWaterSurfaceHeight();
        float iceY = GetIceHeight();

        bool isAirborne = position.y > groundY + 0.01f;

        if (IsJumping || isAirborne)
        {
            VerticalVelocity += gravity * Runner.DeltaTime;
            position.y += VerticalVelocity * Runner.DeltaTime;

            // Only end jump when hitting solid ground
            if (position.y <= groundY && position.y <= iceY)
            {
                position.y = groundY;
                VerticalVelocity = 0f;
                IsJumping = false;
                EnableMovement();
            }

            State.Position = position;
        }
    }

    public void EnableMovement()
    {
        movementEnabled = true;
    }

    public void DisableMovement()
    {
        movementEnabled = false;
    }


    public override void Spawned()
    {
        _initial = default;
        Teleport(transform.position, transform.rotation);
    }
    public float GetGroundHeight()
    {
        Vector3 origin = State.Position + Vector3.up * 5f;
        Ray ray = new Ray(origin, Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, 10f, groundLayer))
        {
            return hit.point.y;
        }

        // If no ground was hit, return current Y position or a sentinel value
        return State.Position.y; // or float.MinValue if you want to detect failure
    }

    public float GetWaterSurfaceHeight()
    {
        Vector3 origin = State.Position + Vector3.up * 5f; // Start above the player
        Ray ray = new Ray(origin, Vector3.down);

        if (Physics.Raycast(ray, out RaycastHit hit, 10f, waterLayer))
        {
            return hit.point.y;
        }

        return State.Position.y; // Fallback to current height
    }
    public float GetIceHeight()
    {
        Vector3 origin = State.Position + Vector3.up * 5f; // Start above the player
        Ray ray = new Ray(origin, Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, 10f, iceLayer))
        {
            return hit.point.y;
        }
        return hit.point.y;
    }
    public bool IsGrounded()
    {
        float groundY = GetGroundHeight();
        float iceY = GetIceHeight();
        return State.Position.y <= groundY + 0.01f; //|| State.Position.y <= iceY + 0.01f;
    }
    public override void Render()
    {
        Render(this, transform, false, false, false, ref _initial);
    }
    [SerializeField] private float swimAcceleration = 5f;
    [SerializeField] private float swimDrag = 2f;
    [SerializeField] public float swimSurfaceY = 0f;
    public Vector3 swimVelocity;
    private Vector3 momentum;
    [SerializeField] private float iceAcceleration = 2f;
    [SerializeField] private float iceFriction = 0.95f;
    public void Move(Vector3 goalVector = default)
    {
        if (!movementEnabled)
            return;
        
        MoveDirection = Mathf.Atan2(goalVector.x, goalVector.z) * Mathf.Rad2Deg;
        Velocity = goalVector.magnitude;

        Vector3 currentVector = Quaternion.Euler(0, (float)MoveDirection, 0) * Vector3.forward * Velocity;
        Vector3 moveVector = currentVector * Runner.DeltaTime;

        Vector3 position = State.Position;

        bool onIce = Physics.Raycast(State.Position + Vector3.up * 0.1f, Vector3.down, 1.5f, iceLayer);
        if (onIce && IsSwimming)
        {
            IsSwimming = false;
            Debug.Log("On ICe");
        }

        if (IsSwimming && !onIce)
        {
            //Collider[] hits = Physics.OverlapSphere(State.Position, 1.5f, groundLayer, QueryTriggerInteraction.Collide);

            //List<Collider> aboveColliders = new List<Collider>();
            //foreach (var col in hits)
            //{
            //    if (col.bounds.Contains(State.Position) || col.bounds.min.y > State.Position.y + 0.2f)
            //    {
            //        aboveColliders.Add(col);
            //    }
            //}

            //float highestY = float.MinValue;
            //Collider topCollider = null;

            //foreach (var col in aboveColliders)
            //{
            //    // Skip bridge colliders
            //    if (col.CompareTag("bridge"))
            //        continue;

            //    float topY = col.bounds.max.y;
            //    if (topY > highestY)
            //    {
            //        highestY = topY;
            //        topCollider = col;
            //    }
            //}

            //if (topCollider != null && IsSwimming)
            //{
            //    //Skip teleport if the top collider is tagged "bridge"
            //    if (topCollider.CompareTag("bridge"))
            //    {
            //        Debug.Log("Teleport blocked: top collider is a bridge.");
            //        return;
            //    }

            //    Vector3 teleportTarget = new Vector3(State.Position.x, highestY + 0.5f, State.Position.z);
            //    bool isClear = !Physics.CheckSphere(teleportTarget, 0.2f, groundLayer);
            //    if (isClear)
            //    {
            //        State.Position = teleportTarget;
            //        swimVelocity = Vector3.zero;
            //        IsClimbingFromSwim = false;

            //        Debug.Log($"Teleported above: {topCollider.name}");
            //        return;
            //    }
            //    else
            //    {
            //        Debug.Log("Teleport target blocked");
            //    }
            //}
            Vector3 input = new Vector3(goalVector.x, 0f, goalVector.z);
            float inputMagnitude = input.magnitude;
            Vector3 inputDir = inputMagnitude > 0.01f ? input.normalized : Vector3.zero;

            // Check if there's ground below
            bool hasGround = Physics.Raycast(State.Position + Vector3.up * 0.1f, Vector3.down, 1.5f, groundLayer);
            float swimSpeed = movementSpeed * 0.5f;
            Vector3 targetVelocity = inputDir * swimSpeed * inputMagnitude;
            targetVelocity = Vector3.ClampMagnitude(targetVelocity, swimSpeed);
            // Accelerate toward target
            swimVelocity = Vector3.MoveTowards(swimVelocity, targetVelocity, swimAcceleration * Runner.DeltaTime);

            // Apply drag if no input
            if (inputDir == Vector3.zero)
            {
                swimVelocity = Vector3.Lerp(swimVelocity, Vector3.zero, swimDrag * Runner.DeltaTime);
            }

            // Define capsule shape
            Vector3 capsuleBottom = State.Position + Vector3.up * 0.2f;
            Vector3 capsuleTop = capsuleBottom + Vector3.up * 0.6f; // swimmer height
            //float capsuleRadius = 0.4f;

            // Horizontal movement only
            Vector3 swimMove = new Vector3(swimVelocity.x, 0f, swimVelocity.z) * Runner.DeltaTime;
            Vector3 moveDir = swimMove.normalized;
            float moveDist = swimMove.magnitude;

                oHit = false;
                float waterPushback = -1f;

                Vector3 forward = transform.forward;
                Vector3 origin = transform.position + Vector3.up * 0.5f; // Slightly above ground
                float sphereRadius = 0.8f;
                float checkDistance = 1f;
                LayerMask obstacleMask = LayerMask.GetMask("HardGround", "SoftGround"); // Adjust as needed
                bool hitObstacle = Physics.CheckSphere(origin + forward * checkDistance, sphereRadius, obstacleMask);
                if (hitObstacle)
                {
                    swimMove += new Vector3(moveVector.x, 0f, moveVector.z) * waterPushback;
                    Debug.Log("Obstacle hit while swimming, bouncing back");
                }


            // Terrain collision check
            //bool blocked = Physics.CapsuleCast(capsuleBottom, capsuleTop, capsuleRadius, moveDir, out RaycastHit hit, moveDist + 0.05f, groundLayer);

            //if (blocked)
            //{
            //    float climbThreshold = 1f;
            //    float playerY = State.Position.y;

            //    // Cast downward from above the hit point to find top surface
            //    Vector3 topSampleOrigin = hit.point + Vector3.up * 2f;
            //    Ray topRay = new Ray(topSampleOrigin, Vector3.down);

            //    if (Physics.Raycast(topRay, out RaycastHit topHit, 3f, groundLayer))
            //    {
            //        float terrainY = topHit.point.y;
            //        float climbHeight = terrainY - playerY;

            //        //Debug.Log($"Climb check: terrainY={terrainY:F2}, playerY={playerY:F2}, climbHeight={climbHeight:F2}");

            //        if (climbHeight > climbThreshold)
            //        {
            //            swimVelocity = Vector3.zero;
            //            //Debug.Log("Blocked: climb height exceeds threshold");
            //            return;
            //        }

            //        // Climb allowed
            //        Vector3 climbTarget = new Vector3(topHit.point.x, terrainY, topHit.point.z);
            //        State.Position = climbTarget + Vector3.up * 0.1f;

            //        swimVelocity = Vector3.zero;
            //        IsClimbingFromSwim = true;
            //        //Debug.Log("Climbed: " + topHit.collider.name);
            //        return;
            //    }
            //    else
            //    {
            //        // Couldn’t find top surface — block movement
            //        swimVelocity = Vector3.zero;
            //        Debug.Log("Blocked: no valid top surface");
            //        return;
            //    }

            //}



            // Apply movement
            Vector3 pos = State.Position + swimMove;
            pos.y = State.Position.y;
            State.Position = pos;
        }

        if (!IsJumping && !IsSwimming)
        { 
            oHit = false;
            float groundPushback = -1.1f;

            Vector3 forward = transform.forward;
            Vector3 origin = transform.position + Vector3.up * 0.5f; // Slightly above ground
            float sphereRadius = 0.2f;
            float checkDistance = 0.2f;
            LayerMask obstacleMask = LayerMask.GetMask("HardGround", "SoftGround", "Bridge", "CraftingTable"); // Adjust as needed
            bool hitObstacle = Physics.CheckSphere(origin + forward * checkDistance, sphereRadius, obstacleMask);
            if (hitObstacle)
            {
                position += new Vector3(moveVector.x, 0f, moveVector.z) * groundPushback;
                Debug.Log("Obstacle hit bouncing back");
            }
        }
        if (IsJumping && oHit == false)
        {
            float airControlFactor = 0.6f;
            
            Vector3 forward = transform.forward;
            Vector3 origin = transform.position + Vector3.up * 0.5f; // Slightly above ground
            float sphereRadius = 0.4f;
            float checkDistance = 0.01f;
            LayerMask obstacleMask = LayerMask.GetMask("HardGround", "SoftGround", "Bridge", "CraftingTable"); // Adjust as needed

            bool hitObstacle = Physics.CheckSphere(origin + forward * checkDistance, sphereRadius, obstacleMask);
            if (!hitObstacle)
            {
                position += new Vector3(moveVector.x, 0f, moveVector.z) * airControlFactor;
            }
            else if (hitObstacle)
            {
                // Bounce back
                position -= new Vector3(moveVector.x, 0f, moveVector.z) * (airControlFactor + .4f);
                oHit = true;
                Debug.Log("Obstacle hit mid-air — bouncing back");
            }
        }
        //else if (IsSwimming && !IsJumping)
        //{
        //    if (!IsClimbingFromSwim)
        //    {
        //        Vector3 descentDir = new Vector3(goalVector.x, 0f, goalVector.z).normalized;
        //        Vector3 capsuleBottom = State.Position + Vector3.up * 0.2f;
        //        Vector3 capsuleTop = capsuleBottom + Vector3.up * 0.6f;
        //        float capsuleRadius = 0.4f;

        //        bool blocked = Physics.CapsuleCast(capsuleBottom, capsuleTop, capsuleRadius, descentDir, 0.2f, groundLayer);
        //        if (!blocked)
        //        {
        //            //float targetY = GetWaterSurfaceHeight();
        //            //position.y = Mathf.MoveTowards(position.y, targetY, -gravity * 0.5f * Runner.DeltaTime);
        //            State.Position = new Vector3(State.Position.x, position.y, State.Position.z);
        //        }
        //    }

        //    IsClimbingFromSwim = false; // Reset flag
        //    return;
        //}
        else
        {

            float moveLength = moveVector.magnitude;
            Vector3 sampleOrigin = position + moveVector;

            // Terrain collision check for climb
            //Vector3 capsuleBottom = State.Position + Vector3.up * 0.2f;
            //Vector3 capsuleTop = capsuleBottom + Vector3.up * 0.6f;
            //float capsuleRadius = 0.4f;
            Vector3 moveDir = transform.forward;

            //if (Physics.CapsuleCast(capsuleBottom, capsuleTop, capsuleRadius, moveDir, out RaycastHit hit, moveLength + 0.05f, groundLayer))
            //{
            //    float climbThreshold = 1f;
            //    float playerY = State.Position.y;

            //    Vector3 topSampleOrigin = hit.point + Vector3.up * 2f;
            //    Ray topRay = new Ray(topSampleOrigin, Vector3.down);
            //    // Only climb if player is moving forward

            //    if (Physics.Raycast(topRay, out RaycastHit topHit, 3f, groundLayer))
            //    {
            //        float terrainY = topHit.point.y;
            //        float climbHeight = terrainY - playerY;
            //        if (climbHeight > 0.1f && climbHeight <= climbThreshold)
            //        {

            //            Vector3 climbTarget = new Vector3(topHit.point.x, terrainY, topHit.point.z);
            //            State.Position = climbTarget + Vector3.up * 0.1f;

            //            IsClimbingFromGround = true;
            //            Debug.Log("Climbed from ground: " + topHit.collider.name);
            //            return;
            //        }

            //        // If climb not allowed, continue with normal movement
            //    }
            //}

            // Normal navmesh movement
            if (NavMesh.SamplePosition(sampleOrigin, out NavMeshHit navHit, moveLength * 2, NavMesh.AllAreas))
            {
                position = navHit.position;
            }
        }
        if (!IsSwimming && !IsClimbingFromSwim)
        {
            State.Position = position;
        }
        IsClimbingFromGround = false;
        IsClimbingFromSwim = false;
    }
    public void Teleport(Vector3? position, Quaternion? rotation)
    {
        Teleport(this, transform, position, rotation);
    }

    private void CheckForObstacles(Vector3 position, Vector3 moveVector)
    {
        float airControlFactor = 0.6f;

        Vector3 forward = transform.forward;
        Vector3 origin = transform.position + Vector3.up * 0.5f; // Slightly above ground
        float sphereRadius = 0.4f;
        float checkDistance = 0.01f;
        LayerMask obstacleMask = LayerMask.GetMask("Default", "HardGround", "SoftGround", "Bridge"); // Adjust as needed

        bool hitObstacle = Physics.CheckSphere(origin + forward * checkDistance, sphereRadius, obstacleMask);

        if (hitObstacle)
        {
            // Bounce back
            position -= new Vector3(moveVector.x, 0f, moveVector.z) * (airControlFactor + .4f);
            oHit = true;
            Debug.Log("Obstacle hit mid-air — bouncing back and locking input");
        }

    }
    public float GetLookRotation()
    {
        return State.Rotation.eulerAngles.y;
    }

    public void SetLookRotation(float yaw)
    {
        State.Rotation = Quaternion.Euler(0, yaw, 0);
    }
}
