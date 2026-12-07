
using UnityEngine;
using System.Collections.Generic;

public class BloodZone : MonoBehaviour
{
    private HashSet<GameObject> enemiesInside = new HashSet<GameObject>();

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
}

