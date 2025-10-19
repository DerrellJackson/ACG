using Fusion;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Turn-based enemy entity. Uses EnemyStats for configuration and responds to turn manager.
/// </summary>
public class Enemy : NetworkBehaviour
{
    [SerializeField] private Camera combatCamera;

    [SerializeField] private NetworkPrefabRef combatManagerPrefab;
    [Header("Enemy Configuration")]
  //  [SerializeField] private EnemyStats stats;
    [SerializeField] private LayerMask playerLayer;

    [SerializeField] public EnemyStats stats;

    [SerializeField] private float fadeInDuration = 2f;
    private float fadeTimer = 0f;
    private bool isFadingIn = true;
    private Renderer[] renderers;

    private float pulseSpeed = 2f;
    private float pulseMagnitude = 0.25f;
    private Vector3 baseScale;

    private string EnemyHealthText;
    private string EnemyMaxHealthText;
    private string EnemyNameText;
    private string EnemyLevelText;
    private Sprite EnemyIcon;

    private string PlayerNameText;
    private string PlayerHealthText;
    private string PlayerMaxHealthText;
    private string PlayerLevelText;
    private Sprite PlayerSprite;

    [Networked] private float CurrentHealth { get; set; }
    [Networked] private float MaxHealth { get; set; }
    [Networked] private NetworkObject Target { get; set; }

    [Header("Wander Settings")]
    [SerializeField] private float wanderRadius = 5f;
    [SerializeField] private float wanderSpeed = 2f;
    [SerializeField] private float detectionRadius = 3f;
    [SerializeField] private float wanderInterval = 2f;
    [SerializeField] private float chaseRadius = 5f;

    private Vector3 wanderTarget;
    private float wanderTimer;
    private bool isChasing = false;
    private bool combatStarted = false;
    private HashSet<PlayerRef> engagedPlayers = new HashSet<PlayerRef>();
    private bool combat = false;
    [SerializeField] private GameObject combatBoxPrefab;
    public override void Spawned()
    {
        base.Spawned();
        if (!Object.HasStateAuthority) return;

        CurrentHealth = stats.currentHealth;
        MaxHealth = CurrentHealth;
        baseScale = transform.localScale;

        renderers = GetComponentsInChildren<Renderer>();
        SetAlpha(1f); // Start fully visible
        fadeTimer = 0f;
        isFadingIn = true;

        Debug.Log($"Spawned enemy: {stats.enemyName} (Level {stats.enemyLevel})");
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority) return;
        if (isFadingIn)
        {
            fadeTimer += Runner.DeltaTime;
            float t = Mathf.Clamp01(fadeTimer / fadeInDuration);
            float alpha = Mathf.Lerp(1f, 0f, t); // Fade from 1 to 0

            SetAlpha(alpha);

            if (t >= 1f)
            {
                isFadingIn = false;
            }

            return; // Skip movement/combat while fading
        }
        if (!combat)
        {
            DetectNearbyPlayers(); // Always scan for players

            if (Target == null)
            {
                Wander();
            }
            else
            {
                ChaseTarget();
                UpdateVisuals();
            }
        }
    }
    private void UpdateVisuals()
    {
        if (isChasing)
        {
            float pulse = 1f + Mathf.Sin(Runner.SimulationTime * pulseSpeed) * pulseMagnitude;
            transform.localScale = baseScale * pulse;
        }
        else
        {
            transform.localScale = baseScale;
        }
    }

    private void SetAlpha(float alpha)
    {
        if (renderers == null) return;

        foreach (var r in renderers)
        {
            foreach (var mat in r.materials)
            {
                if (mat.HasProperty("_Alpha"))
                {
                    mat.SetFloat("_Alpha", alpha);
                }
                else if (mat.HasProperty("_Color"))
                {
                    Color c = mat.color;
                    c.a = alpha;
                    mat.color = c;
                }
            }
        }
    }

    private void Wander()
    {
        wanderTimer -= Runner.DeltaTime;

        if (wanderTimer <= 0f)
        {
            Vector2 randomXZ = Random.insideUnitCircle * wanderRadius;
            wanderTarget = new Vector3(transform.position.x + randomXZ.x, transform.position.y, transform.position.z + randomXZ.y);
            wanderTimer = wanderInterval;
        }

        Vector3 direction = (wanderTarget - transform.position).normalized;
        transform.position += direction * wanderSpeed * Runner.DeltaTime;
    }

    public void CheckCombatReset()
    {
        if (engagedPlayers.Count == 0)
        {
            combatStarted = false;
            Debug.Log($"{stats.enemyName} is no longer in combat.");
        }
    }

    private void DetectNearbyPlayers()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius, playerLayer);

        NetworkObject closestPlayer = null;
        float closestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            NetworkObject playerObj = hit.GetComponent<NetworkObject>();
            if (playerObj == null) continue;

            PlayerRef playerRef = playerObj.StateAuthority;
            if (playerRef == PlayerRef.None) continue;

            NetworkObject registeredPlayer = Runner.GetPlayerObject(playerRef);
            if (registeredPlayer != playerObj) continue;

            float distance = Vector3.Distance(transform.position, playerObj.transform.position);

            // Track closest player for chasing
            if (Target == null && distance < closestDistance)
            {
                closestPlayer = playerObj;
                closestDistance = distance;
            }

            // Check for combat trigger
            float contactDistance = 0.5f;
            if (distance <= contactDistance && !engagedPlayers.Contains(playerRef))
            {
                engagedPlayers.Add(playerRef);

                if (playerObj.TryGetComponent(out NavmeshController navController))
                {
                    TriggerCombat(navController, this.GetComponent<NetworkObject>());

                    Character character = navController.GetComponent<Character>();

                    SetUILogic(character);

                    character.RpcOpenCombatUI();
                    
                }
            }
        }

        // Assign chase target after loop
        if (Target == null && closestPlayer != null)
        {
            SetTarget(closestPlayer);
            isChasing = true;
            Debug.Log($"{stats.enemyName} is now chasing {closestPlayer.name}");
        }
    }

    public void FleeCombat()
    {
        Collider[] hits = Physics.OverlapSphere(playerCombatSpawn.position, detectionRadius, playerLayer);
        foreach (Collider hit in hits)
        {
            PlayerRef player = hit.GetComponent<PlayerRef>();
            NetworkObject playerObj = hit.GetComponent<NetworkObject>();

            if (player != null)
            {
                if (playerObj.TryGetComponent(out NavmeshController playerController))
                {

                    Vector3 backToTop = backToTopSpawn.position;
                    playerController.Teleport(backToTop, Quaternion.LookRotation(backToTop));
                
                }
                    DisengagePlayer(player);
            }
        }
    }

    public void DisengagePlayer(PlayerRef playerRef)
    {
        if (engagedPlayers.Contains(playerRef))
        {
            engagedPlayers.Remove(playerRef);
            Debug.Log($"{stats.enemyName} disengaged PlayerRef {playerRef}.");
        }
    }
    [SerializeField] private Transform playerCombatSpawn;
    [SerializeField] private Transform enemyCombatSpawn;
    [SerializeField] private Transform backToTopSpawn;
    private void TriggerCombat(NavmeshController playerController, NetworkObject enemyObj)
    {
        Vector3 playerSpawn = playerCombatSpawn.position;
        Vector3 enemySpawn = enemyCombatSpawn.position;

        // Use NavmeshController's teleport for player
        playerController.Teleport(playerSpawn, Quaternion.LookRotation(enemySpawn - playerSpawn));

        // Use default teleport for enemy
        TeleportToCombat(enemyObj, enemySpawn, Quaternion.LookRotation(playerSpawn - enemySpawn));

        // Spawn combat box at enemy position
        Instantiate(combatBoxPrefab, enemyObj.transform.position, Quaternion.identity);

        // Switch camera only for local player
        if (playerController.Object.HasInputAuthority)
        {
            CameraController.DisableCamera();
            ActivateCombatCamera();
        }
        playerController.DisableMovement();

        combat = true;
        Debug.Log($"Combat triggered: {enemyObj.name} vs {playerController.name}");
    }

    private void SetUILogic(Character player)
    {
        EnemyHealthText = stats.maxHealth.ToString();
        EnemyLevelText = stats.enemyLevel.ToString();
        EnemyNameText = stats.enemyName.ToString();
        
        EnemyMaxHealthText = EnemyHealthText;
        
        PlayerMaxHealthText = player.maxHealth.ToString();
        PlayerLevelText = player.Level.ToString();
        PlayerNameText = player.Nickname.ToString();
        PlayerHealthText = player.currentHealth.ToString();

        if (InterfaceManager.instance != null)
        {
            InterfaceManager.instance.combatScreen.gameObject.SetActive(true);
        }

        InterfaceManager interfaceManager = InterfaceManager.instance;

        interfaceManager.gameplayHUD.gameObject.SetActive(false);   //disable it temp

        interfaceManager.enemyHealth.text = "HP: " + EnemyHealthText;
     //   interfaceManager.enemyMaxHealth.text = EnemyMaxHealthText;
        interfaceManager.enemyName.text = "Name: " + EnemyNameText;
        interfaceManager.enemyLevel.text = "Level: " + EnemyLevelText;

        interfaceManager.playerHealth.text = "HP: " + PlayerHealthText;
       // interfaceManager.playerMaxHealth.text = PlayerMaxHealthText;
        interfaceManager.playerName.text = "Name: " + PlayerNameText;
        interfaceManager.playerLevel.text = "Level: " + PlayerLevelText;
    }

    private void TeleportToCombat(NetworkObject obj, Vector3 position, Quaternion rotation)
    {
        if (obj.TryGetComponent(out NetworkTransform nt))
        {
            nt.Teleport(position, rotation);
        }
        else
        {
            obj.transform.SetPositionAndRotation(position, rotation);
        }
    }
    private void ActivateCombatCamera()
    {
        // Disable player camera
        Camera mainCam = Camera.main;
        if (mainCam != null) mainCam.enabled = false;

        // Enable combat camera
        if (combatCamera != null) combatCamera.enabled = true;
    }
    private void DeactivateCombatCamera()
    {
        if (combatCamera != null) combatCamera.enabled = false;

        Camera mainCam = Camera.main;
        if (mainCam != null) mainCam.enabled = true;
    }

    private void ChaseTarget()
    {
        if (Target == null)
        {
            isChasing = false;
            return;
        }

        float distance = Vector3.Distance(transform.position, Target.transform.position);
        PlayerRef playerRef = Target.StateAuthority;

        // Start combat if close enough
        float contactDistance = 0.5f;
        if (distance <= contactDistance && !engagedPlayers.Contains(playerRef))
        {
            engagedPlayers.Add(playerRef);
            CombatTurnManager combatManager = FindObjectOfType<CombatTurnManager>();
            if (combatManager != null)
            {
                if (!combatStarted)
                {
                    combatStarted = true;
                    List<NetworkObject> participants = new List<NetworkObject> { this.Object, Target };
                    Debug.Log($"{stats.enemyName} started combat with PlayerRef {playerRef}.");
                }
                else
                {
                    Debug.Log($"{stats.enemyName} added PlayerRef {playerRef} to ongoing combat.");
                }
            }
        }

        // Stop chasing if target escapes
        if (distance > chaseRadius)
        {
            Debug.Log($"{stats.enemyName} lost sight of target. Returning to wander.");
            Target = null;
            isChasing = false;
            wanderTimer = 0f;
            return;
        }

        // Move toward target
        Vector3 direction = (Target.transform.position - transform.position).normalized;
        transform.position += direction * wanderSpeed * Runner.DeltaTime;
    }

    public virtual void ExecuteTurn()
    {
        if (Target == null)
        {
            Debug.Log($"{stats.enemyName} has no target.");
            return;
        }

        if (Target.TryGetComponent(out Enemy targetEnemy))
        {
            targetEnemy.TakeDamage(1);
        }
        else if (Target.TryGetComponent(out NetworkBehaviour targetEntity))
        {
            Debug.LogWarning($"{Target.name} does not implement TakeDamage.");
        }
    }

    public void SetTarget(NetworkObject target)
    {
        if (!Object.HasStateAuthority) return;
        Target = target;
    }

    public virtual void TakeDamage(byte amount)
    {
        if (!Object.HasStateAuthority) return;

        CurrentHealth = (byte)Mathf.Max(0, CurrentHealth - amount);
        Debug.Log($"{stats.enemyName} took {amount} damage. Remaining HP: {CurrentHealth}");

        if (CurrentHealth == 0)
            Die();
    }

    protected virtual void Die()
    {
        Debug.Log($"{stats.enemyName} has died.");

        if (Runner != null && stats.IsKO == true)
        {
            Runner.Spawn(stats.deadEnemy, transform.position, Quaternion.identity);
        }

        Runner.Despawn(Object);
    }

    // Accessors
    public int GetSpeed() => stats.speed;
    public string GetEnemyName() => stats.enemyName;
    public Sprite GetIcon() => stats.enemyIcon;
    public bool IsBoss() => stats.isBoss;
 //   public EnemyStats GetStats() => stats;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius); // detectionRadius

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.5f); // contactDistance

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, wanderRadius); // wanderRadius

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, chaseRadius); // chaseRadius
    }
}