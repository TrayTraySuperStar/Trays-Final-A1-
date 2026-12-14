using NUnit.Framework;
using System.Collections;
using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;
    public Transform player;
    public Transform[] spawnPoints;
    public float spawnInterval = 3f;
    public int maxZombies = 10;

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.Find("Player");
            if (p != null) player = p.transform;
        }

        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (zombiePrefab == null || spawnPoints == null || spawnPoints.Length == 0)
                continue;

            int currentZombies = FindObjectsByType<ZombieHealth>(FindObjectsSortMode.None).Length;
            if (currentZombies >= maxZombies)
                continue;

            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
            if (point == null) continue; // Prevents errors if a spawn point was destroyed

            GameObject zombie = Instantiate(zombiePrefab, point.position, Quaternion.identity);

            // Guarantee spawned zombie has ZombieHealth active
            if (zombie.GetComponent<ZombieHealth>() == null)
                zombie.AddComponent<ZombieHealth>();
        }
    }
}
