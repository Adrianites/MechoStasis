using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject enemyPool;

    public void SpawnWave(int enemyCount, float spawnDelay, Transform[] spawnPoints)
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
            return;

        StartCoroutine(SpawnEnemies(enemyCount, spawnDelay, spawnPoints));
    }

    private IEnumerator SpawnEnemies(int enemyCount, float spawnDelay, Transform[] spawnPoints)
    {
        for (int i = 0; i < enemyCount; i++)
        {
            Transform currentSpawnPoint = spawnPoints[i % spawnPoints.Length];

            if (currentSpawnPoint == null)
                continue;

            if (enemyPool != null)
            {
                enemyPool.GetComponent<ObjectPool>().GetObject(currentSpawnPoint.position, currentSpawnPoint.rotation, enemyPool.transform);
            }
            else
            {
                Instantiate(enemyPrefab, currentSpawnPoint.position, currentSpawnPoint.rotation);
            }

            yield return new WaitForSeconds(spawnDelay);
        }
    }

    private void OnEnable()
    {
        SpawnEnemyTrigger.OnSpawnWave += SpawnWave;
    }

    private void OnDisable()
    {
        SpawnEnemyTrigger.OnSpawnWave -= SpawnWave;
    }
}