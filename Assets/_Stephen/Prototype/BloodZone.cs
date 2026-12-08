using UnityEngine;
using System.Collections.Generic;

public class BloodZone : MonoBehaviour
{
    [Header("Kill Objective")]
    public int requiredKills = 5;
    public int currentKills = 0;

    private static List<BloodZone> allBloodZones = new List<BloodZone>();
    private HashSet<GameObject> enemiesInside = new HashSet<GameObject>();

    private void OnEnable()
    {
        if (!allBloodZones.Contains(this))
        {
            allBloodZones.Add(this);
        }
    }

    private void OnDisable()
    {
        allBloodZones.Remove(this);
        enemiesInside.Clear();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemiesInside.Add(other.gameObject);
            Debug.Log("Enemy entered BloodZone: " + other.gameObject.name);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemiesInside.Remove(other.gameObject);
            Debug.Log("Enemy exited BloodZone: " + other.gameObject.name);
        }
    }

    public bool IsEnemyInside(GameObject enemy)
    {
        return enemiesInside.Contains(enemy);
    }

    public bool IsComplete()
    {
        //add audio
        return currentKills >= requiredKills;
    }

    public static bool RegisterKill(GameObject enemy)
    {
        foreach (BloodZone zone in allBloodZones)
        {
            if (zone != null && zone.IsEnemyInside(enemy))
            {
                if (!zone.IsComplete())
                {
                    zone.currentKills++;
                }

                return true;
            }
        }

        return false;
    }
}
