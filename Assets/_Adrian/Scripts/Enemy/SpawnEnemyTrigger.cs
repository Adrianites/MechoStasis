using UnityEngine;

public class SpawnEnemyTrigger : MonoBehaviour
{
    public delegate void SpawnWave(int enemyCount, float spawnDelay, Transform[] spawnPoints);
    public static event SpawnWave OnSpawnWave;

    public int enemyCount = 10;
    public float spawnDelay = 1f;
    public Transform[] spawnPoints;
    public bool infiniteSpawnTillConditionMet = false;
    private bool spawnConditionMet = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (spawnPoints == null || spawnPoints.Length == 0)
                return;
            if (infiniteSpawnTillConditionMet)
            {
                // Start spawning enemies infinitely until the condition is met
            }
            else
            {
                OnSpawnWave?.Invoke(enemyCount, spawnDelay, spawnPoints);
            }
            
        }
    }

    public void SetKillObjectiveConditionMet(bool conditionMet)
    {
        spawnConditionMet = conditionMet;
    }

    private void OnEnable()
    {
        BloodZone.killObjectiveMet += SetKillObjectiveConditionMet;
    }

    private void OnDisable()
    {
        BloodZone.killObjectiveMet -= SetKillObjectiveConditionMet;
    }
}