using UnityEngine;
using System.Collections;

public class KrakenAttack : MonoBehaviour
{
    public GameObject warningPrefab;
    public GameObject tentaclePrefab;

    public float spawnRadius = 20f;
    public float spawnHeight = 0f;

    public float minSpawnInterval = 1f;
    public float maxSpawnInterval = 4f;

    public float spawnDelay = 3f;
    public float tentacleLifetime = 2f;

    private void Start()
    {
        StartCoroutine(Attack());
    }

    private IEnumerator Attack()
    {
        while (true)
        {
            // Start spawning a tentacle
            StartCoroutine(SpawnTentacle());

            // Wait a random amount of time before next spawn
            float randomInterval = Random.Range(minSpawnInterval, maxSpawnInterval);

            yield return new WaitForSeconds(randomInterval);
        }
    }

    private IEnumerator SpawnTentacle()
    {
        // Random pos inside karaken radius
        Vector2 randomPos = Random.insideUnitCircle * spawnRadius;

        Vector3 spawnPos = new Vector3(transform.position.x + randomPos.x, spawnHeight, transform.position.z + randomPos.y);

        // Spawn warning circle
        GameObject circleSpot = Instantiate(warningPrefab, spawnPos, Quaternion.identity);

        yield return new WaitForSeconds(spawnDelay);

        Destroy(circleSpot);

        // Spawn tentacle
        GameObject tentacle = Instantiate(tentaclePrefab, spawnPos, Quaternion.identity);

        // Remove tentacle after its lifetime
        Destroy(tentacle, tentacleLifetime);
    }

}
