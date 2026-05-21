using UnityEngine;
using UnityEngine.AI;

public class MagazinePickupSpawner : MonoBehaviour
{
    [SerializeField] private GameObject pickupPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float spawnRadius = 80f;
    [SerializeField] private float safeDistance = 20f;
    [SerializeField] private float spawnInterval = 60f;

    private float timer;
    private Collider[] noSpawnZones;
    private GameObject currentPickup;

    [System.Obsolete]
    void Start()
    {
        noSpawnZones = FindObjectsOfType<BoxCollider>();
    }

    void Update()
    {
        // If a pickup already exists, do nothing
        if (currentPickup != null)
            return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnPickup();
        }
    }

    void SpawnPickup()
    {
        Vector3 spawnPos = GetValidSpawnPoint();

        if (spawnPos != Vector3.zero)
        {
            currentPickup = Instantiate(pickupPrefab, spawnPos, Quaternion.identity);
        }
    }

    Vector3 GetValidSpawnPoint()
    {
        for (int attempt = 0; attempt < 30; attempt++)
        {
            Vector3 randomPos = player.position + Random.insideUnitSphere * spawnRadius;
            randomPos.y = 3.7f; // force pickup to spawn at Y = 3.7


            if (Vector3.Distance(randomPos, player.position) < safeDistance)
                continue;

            if (NavMesh.SamplePosition(randomPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                if (IsInsideNoSpawnZone(hit.position))
                    continue;

                Vector3 finalPos = hit.position;
                finalPos.y = 3.7f; // ensure final spawn height
                return finalPos;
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


    public void PickupCollected()
    {
        currentPickup = null;
    }
}