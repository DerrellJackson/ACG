using UnityEngine;
using Fusion;
using System.Collections.Generic;

public class EnemySpawner : NetworkBehaviour
{
    [Header("Spawn Area")]
    public Vector3 center = Vector3.zero;
    public Vector3 size = new Vector3(20f, 0f, 20f);
    public LayerMask groundLayer;

    [Header("Enemy Prefabs")]
    public EnemySpawnEntry[] enemyTypes;

    [Header("Spawn Settings")]
    public int maxConcurrentEnemies = 5;
    public int maxTotalEnemies = 20;
    public float spawnInterval = 5f;

    [Header("Fusion")]
    public PlayerRef spawnAuthority = PlayerRef.None;

    private List<NetworkObject> activeEnemies = new List<NetworkObject>();
    private int totalSpawned = 0;
    private float spawnTimer = 0f;
    private Transform entitiesParent;

    public override void Spawned()
    {
        if (!Object.HasStateAuthority) return;

        GameObject entitiesGO = GameObject.Find("Entities");
        if (entitiesGO != null)
        {
            entitiesParent = entitiesGO.transform;
        }
        else
        {
            Debug.LogWarning("Entities GameObject not found — enemies will remain unparented.");
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!Object.HasStateAuthority || Runner == null) return;

        spawnTimer += Runner.DeltaTime;

        // Clean up inactive enemies
        activeEnemies.RemoveAll(e => e == null || !e.gameObject.activeInHierarchy);

        if (spawnTimer >= spawnInterval &&
            activeEnemies.Count < maxConcurrentEnemies &&
            totalSpawned < maxTotalEnemies)
        {
            TrySpawnEnemy();
            spawnTimer = 0f;
        }
    }

    void TrySpawnEnemy()
    {
        Vector3 spawnPos = GetValidSpawnPosition();
        if (spawnPos == Vector3.zero) return;

        NetworkPrefabRef prefabToSpawn = ChooseWeightedEnemyPrefab();
        if (!prefabToSpawn.IsValid) return;

        NetworkObject enemy = Runner.Spawn(prefabToSpawn, spawnPos, Quaternion.identity, spawnAuthority);
        if (enemy != null)
        {
            if (entitiesParent != null)
                enemy.transform.SetParent(entitiesParent);

            activeEnemies.Add(enemy);
            totalSpawned++;
        }
    }

    Vector3 GetValidSpawnPosition()
    {
        for (int i = 0; i < 10; i++)
        {
            Vector3 randomPos = center + new Vector3(
                Random.Range(-size.x / 2f, size.x / 2f),
                10f,
                Random.Range(-size.z / 2f, size.z / 2f)
            );

            if (Physics.Raycast(randomPos, Vector3.down, out RaycastHit hit, 20f, groundLayer))
            {
                return hit.point;
            }
        }

        return Vector3.zero;
    }

    NetworkPrefabRef ChooseWeightedEnemyPrefab()
    {
        float totalWeight = 0f;
        foreach (var entry in enemyTypes)
            totalWeight += entry.spawnChance;

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        foreach (var entry in enemyTypes)
        {
            cumulative += entry.spawnChance;
            if (roll <= cumulative)
                return entry.prefab;
        }

        return default;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(center, size);
    }
}

[System.Serializable]
public struct EnemySpawnEntry
{
    public NetworkPrefabRef prefab;
    [Range(0f, 100f)] public float spawnChance;
}