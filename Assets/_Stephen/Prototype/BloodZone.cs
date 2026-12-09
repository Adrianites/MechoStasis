using UnityEngine;
using System.Collections.Generic;

public class BloodZone : MonoBehaviour
{
    [Header("Kill Objective")]
    public int requiredKills = 5;
    public int currentKills = 0;

    [Header("Audio")]
    public AudioSource bloodZoneAudioSource;

    public delegate void KillObjectiveMet(bool isMet);
    public static event KillObjectiveMet killObjectiveMet;

    private static List<BloodZone> allBloodZones = new List<BloodZone>();

    private HashSet<GameObject> enemiesInside = new HashSet<GameObject>();
    private HashSet<GameObject> registeredKills = new HashSet<GameObject>();

    private bool objectiveCompleted = false;

    private void OnEnable()
    {
        if (!allBloodZones.Contains(this))
        {
            allBloodZones.Add(this);
        }

        objectiveCompleted = currentKills >= requiredKills;
    }

    private void OnDisable()
    {
        allBloodZones.Remove(this);
        enemiesInside.Clear();
        registeredKills.Clear();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemiesInside.Add(other.gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemiesInside.Remove(other.gameObject);
        }
    }

    public bool IsEnemyInside(GameObject enemy)
    {
        return enemiesInside.Contains(enemy);
    }

    public bool IsComplete()
    {
        return objectiveCompleted;
    }

    public static bool RegisterKill(GameObject enemy)
    {
        if (enemy == null)
            return false;

        foreach (BloodZone zone in allBloodZones)
        {
            if (zone == null)
                continue;

            if (zone.objectiveCompleted)
                continue;

            if (!zone.IsEnemyInside(enemy))
                continue;

            if (!zone.registeredKills.Add(enemy))
                return false;

            zone.currentKills++;

            if (zone.currentKills >= zone.requiredKills)
            {
                zone.CompleteObjective();
            }

            return true;
        }

        return false;
    }

    private void CompleteObjective()
    {
        if (objectiveCompleted)
            return;

        objectiveCompleted = true;

        if (bloodZoneAudioSource != null)
        {
            bloodZoneAudioSource.Play();
        }

        killObjectiveMet?.Invoke(true);

        Debug.Log("BloodZone objective completed!");
    }
}
