using UnityEngine;

public class SpawnEnemyTrigger : MonoBehaviour
{
    public delegate void SpawnWave(int enemyCount, float spawnDelay, Transform[] spawnPoints);
    public static event SpawnWave OnSpawnWave;

    public int enemyCount = 10;
    public float spawnDelay = 1f;
    public Transform[] spawnPoints;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (spawnPoints == null || spawnPoints.Length == 0)
                return;

            OnSpawnWave?.Invoke(enemyCount, spawnDelay, spawnPoints);
        }
    }
}