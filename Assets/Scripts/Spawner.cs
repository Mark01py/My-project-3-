using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Prefabs para spawn")]
    [SerializeField] private GameObject prefabToSpawn;
    [SerializeField] private GameObject secondPrefabToSpawn;
    [SerializeField] private GameObject thirdPrefabToSpawn;

    [Header("Quantidade e espaçamento")]
    [SerializeField] private int spawnCount = 10;
    [SerializeField] private float spawnRadius = 5f;

    [Header("Patrulha")]
    [SerializeField] private Transform[] patrolPoints;

    void Start()
    {
        if (prefabToSpawn == null && secondPrefabToSpawn == null && thirdPrefabToSpawn == null)
        {
            Debug.LogWarning("Spawner: nenhum prefab foi selecionado.");
            return;
        }

        for (int i = 0; i < spawnCount; i++)
        {
            GameObject prefabToInstantiate = GetRandomPrefab();

            if (prefabToInstantiate == null)
            {
                continue;
            }

            Vector3 randomOffset = Random.insideUnitSphere * spawnRadius;
            randomOffset.y = 0f;
            Vector3 spawnPosition = transform.position + randomOffset;
            GameObject spawned = Instantiate(prefabToInstantiate, spawnPosition, Quaternion.identity);

            // rota de patrulha do spawner: os zumbis andam entre esses pontos (PatrolPoint_A, B, C, D)
            if (patrolPoints != null && patrolPoints.Length > 0)
            {
                EnemyMovement movement = spawned.GetComponent<EnemyMovement>();
                if (movement != null) movement.patrolPoints = patrolPoints;
            }
        }
    }

    private GameObject GetRandomPrefab()
    {
        GameObject[] prefabs = { prefabToSpawn, secondPrefabToSpawn, thirdPrefabToSpawn };

        int availableCount = 0;
        foreach (GameObject prefab in prefabs)
        {
            if (prefab != null)
            {
                availableCount++;
            }
        }

        if (availableCount == 0)
        {
            return null;
        }

        int randomIndex = Random.Range(0, availableCount);
        int currentIndex = 0;

        foreach (GameObject prefab in prefabs)
        {
            if (prefab == null)
            {
                continue;
            }

            if (currentIndex == randomIndex)
            {
                return prefab;
            }

            currentIndex++;
        }

        return null;
    }
}
