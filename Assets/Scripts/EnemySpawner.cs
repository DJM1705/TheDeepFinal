using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float spawnRadius = 80f;
    [SerializeField] private float safeDistance = 20f;
    [SerializeField] private int enemiesPerWave = 8;
    [SerializeField] private float spawnInterval = 60f;

    private float timer;
    private Collider[] noSpawnZones;

    [System.Obsolete]
    void Start()
    {
        // Cache all no‑spawn volumes in the scene
        noSpawnZones = FindObjectsOfType<BoxCollider>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnWave();
        }
    }

    void SpawnWave()
    {
        for (int i = 0; i < enemiesPerWave; i++)
        {
            Vector3 spawnPos = GetValidSpawnPoint();
            if (spawnPos != Vector3.zero)
            {
                GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
                enemy.GetComponent<EnemyAI>().player = (player);
            }
        }
    }

    Vector3 GetValidSpawnPoint()
    {
        for (int attempt = 0; attempt < 30; attempt++)
        {
            Vector3 randomPos = player.position + Random.insideUnitSphere * spawnRadius;
            randomPos.y = player.position.y;

            if (Vector3.Distance(randomPos, player.position) < safeDistance)
                continue;

            // Find nearest NavMesh point
            if (NavMesh.SamplePosition(randomPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                // Check if inside any no‑spawn zone
                if (IsInsideNoSpawnZone(hit.position))
                    continue;

                return hit.position;
            }
        }

        return Vector3.zero;
    }

    bool IsInsideNoSpawnZone(Vector3 position)
    {
        foreach (var zone in noSpawnZones)
        {
            if (zone == null) continue; // skip destroyed colliders

            if (zone.isTrigger && zone.bounds.Contains(position))
                return true;
        }
        return false;
    }

}