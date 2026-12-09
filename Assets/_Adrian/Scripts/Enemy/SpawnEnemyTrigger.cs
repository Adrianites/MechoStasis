using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemyTrigger : MonoBehaviour
{
    public delegate void SpawnWave(int enemyCount, float spawnDelay, Transform[] spawnPoints);
    public static event SpawnWave OnSpawnWave;

    public int enemyCount = 10;
    public float spawnDelay = 1f;
    public Transform[] spawnPoints;

    public bool infiniteSpawnTillConditionMet = false;
    public ObjectPool enemyPool;
    public int maxActiveEnemies = 20;

    private readonly List<GameObject> activeEnemies = new List<GameObject>();
    private bool hasBeenActivated = false;
    private bool spawnConditionMet = false;

    private void OnEnable()
    {
        BloodZone.killObjectiveMet += SetKillObjectiveConditionMet;
    }

    private void OnDisable()
    {
        BloodZone.killObjectiveMet -= SetKillObjectiveConditionMet;
        StopAllCoroutines();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasBeenActivated || !other.CompareTag("Player"))
            return;

        if (enemyPool == null || spawnPoints == null || spawnPoints.Length == 0)
            return;

        hasBeenActivated = true;
        StartCoroutine(SpawnEnemies());
    }

    public void SetKillObjectiveConditionMet(bool conditionMet)
    {
        if (hasBeenActivated)
            spawnConditionMet = conditionMet;
    }

    private IEnumerator SpawnEnemies()
    {
        var wait = new WaitForSeconds(spawnDelay);
        int spawnedCount = 0;

        while (ShouldKeepSpawning(spawnedCount))
        {
            activeEnemies.RemoveAll(enemy => enemy == null || !enemy.activeInHierarchy);

            if (activeEnemies.Count < maxActiveEnemies && SpawnEnemy())
                spawnedCount++;

            yield return wait;
        }
    }

    private bool ShouldKeepSpawning(int spawnedCount)
    {
        if (infiniteSpawnTillConditionMet)
            return !spawnConditionMet;

        return spawnedCount < enemyCount;
    }

    private bool SpawnEnemy()
    {
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject enemy = enemyPool.GetObject(point.position, point.rotation, enemyPool.transform);

        if (enemy == null)
            return false;

        activeEnemies.Add(enemy);
        return true;
    }
}