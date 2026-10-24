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
            Instantiate(prefabToInstantiate, spawnPosition, Quaternion.identity);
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
