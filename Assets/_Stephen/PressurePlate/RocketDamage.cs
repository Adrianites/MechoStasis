
using UnityEngine;

public class RocketDamage : MonoBehaviour
{
    [SerializeField] private int damage = 10;

    private void OnTriggerEnter(Collider other)
    {
        EnemyHealthHandler enemy =
            other.GetComponentInParent<EnemyHealthHandler>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Debug.Log("Enemy damaged!");
        }
    }
}
