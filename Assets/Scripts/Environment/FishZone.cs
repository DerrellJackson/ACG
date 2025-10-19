using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishZone : MonoBehaviour
{
    public Bounds spawnBounds;
    public int maxFish = 20;
    public GameObject fishPrefab;
    public List<GameObject> activeFish = new();

    public void SpawnFish()
    {
        if (activeFish.Count >= maxFish) return;

        Vector3 randomPos = new Vector3(
            Random.Range(spawnBounds.min.x, spawnBounds.max.x),
            Random.Range(spawnBounds.min.y, spawnBounds.max.y),
            Random.Range(spawnBounds.min.z, spawnBounds.max.z)
        );

        GameObject fish = Instantiate(fishPrefab, randomPos, Quaternion.identity);
        activeFish.Add(fish);
    }

}
