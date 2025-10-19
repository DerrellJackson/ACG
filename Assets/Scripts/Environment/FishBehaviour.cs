using UnityEngine;
using Fusion;

public class FishBehaviour : NetworkBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float idleChance = 0.2f;
    [SerializeField] private float idleDuration = 2f;
    [SerializeField] private float directionChangeInterval = 3f;

    [Header("Visual Settings")]
    [SerializeField] private Transform visualRoot;
    [SerializeField] private SpriteRenderer visualSprite;
    [SerializeField] private float submergeSpeedThreshold = 4f;
    [SerializeField] private float submergedYOffset = -0.5f;
    [SerializeField] private float fadeDuration = 0.5f;

    [Header("Visual Rotation")]
    [SerializeField] private float visualRotationOffset = 90f; // adjust based the sprite's default facing

    [Header("Layer Enforcement")]
    [SerializeField] private LayerMask water;

    [Header("Collision Settings")]
    [SerializeField] private LayerMask ground;
    [SerializeField] private float obstacleCheckDistance = 0.5f;
    [SerializeField] private float obstacleCheckRadius = 0.25f;

    [Header("Bobbing Settings")]
    [SerializeField] private float bobbingAmplitude = 0.1f;
    [SerializeField] private float bobbingFrequency = 1.5f;

    private float bobbingTimer;

    private Vector3 moveDirection;
    private float nextDirectionChangeTime;
    private float idleTimer;
    private Color originalColor;
    private bool isIdle;

    public override void Spawned()
    {
        if (visualSprite != null)
        {
            originalColor = visualSprite.color;
        }

        if (gameObject.layer != water)
        {
            gameObject.layer = water;
        }

        PickNewDirection();
    }
    private void EnforceWaterContact()
    {
        Ray ray = new Ray(transform.position + Vector3.up, Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, 5f, water))
        {
            Vector3 pos = transform.position;
            pos.y = hit.point.y;
            transform.position = pos;
        }
    }
    public override void FixedUpdateNetwork()
    {
        if (!HasStateAuthority) return;

        // Enforce layer
        if (gameObject.layer != water)
        {
            gameObject.layer = water;
        }

        if (isIdle)
        {
            idleTimer -= Runner.DeltaTime;
            if (idleTimer <= 0f)
            {
                isIdle = false;
                PickNewDirection();
            }
            return;
        }

        bobbingTimer += Runner.DeltaTime;

        if (Runner.SimulationTime >= nextDirectionChangeTime)
        {
            if (Random.value < idleChance)
            {
                isIdle = true;
                idleTimer = idleDuration;
                moveDirection = Vector3.zero;
            }
            else
            {
                PickNewDirection();
            }
        }

        // Check for ground collision using SphereCast
        Vector3 origin = transform.position;
        Vector3 direction = moveDirection;
        float distance = obstacleCheckDistance;

        bool isNearGround = Physics.CheckSphere(transform.position, obstacleCheckRadius, ground);
        if (isNearGround)
        {
            PickNewDirection();
            return;
        }

        // Move fish
        Vector3 movement = moveDirection * moveSpeed * Runner.DeltaTime;
        transform.position += movement;

        // Face movement direction
        if (moveDirection != Vector3.zero)
            transform.forward = moveDirection;

        // Visual submerge + fade
        UpdateVisualEffects();
        EnforceWaterContact();
    }

    private void PickNewDirection()
    {
        Vector3 randomDir;
        int attempts = 5;

        do
        {
            float angle = Random.Range(0f, 360f);
            randomDir = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)).normalized;
            attempts--;
        }
        while (Physics.CheckSphere(transform.position + randomDir * obstacleCheckDistance, obstacleCheckRadius, ground) && attempts > 0);

        moveDirection = randomDir;
        nextDirectionChangeTime = Runner.SimulationTime + directionChangeInterval;
    }

    private void UpdateVisualEffects()
    {
        if (visualRoot == null) return;

        // Determine facing direction
        int facingSign = moveDirection.x < 0f ? -1 : 1;

        // Flip visual scale
        Vector3 localScale = visualRoot.localScale;
        localScale.x = Mathf.Abs(localScale.x) * facingSign;
        visualRoot.localScale = localScale;

        // Apply rotation offset based on facing
        float rotationY = facingSign > 0 ? visualRotationOffset : -visualRotationOffset;
        visualRoot.localRotation = Quaternion.Euler(0f, rotationY, 0f);

        // Bobbing motion
        float bobOffset = Mathf.Sin(bobbingTimer * bobbingFrequency) * bobbingAmplitude;
        Vector3 targetLocalPos = new Vector3(0f, bobOffset, 0f);
        visualRoot.localPosition = Vector3.Lerp(visualRoot.localPosition, targetLocalPos, Runner.DeltaTime * 5f);
    }
}