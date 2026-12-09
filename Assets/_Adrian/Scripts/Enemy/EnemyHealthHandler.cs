using UnityEngine;
using Unity.Behavior;
using System.Collections;
using UnityEngine.AI;

public class EnemyHealthHandler : MonoBehaviour, IDamageable
{
    [SerializeField] public int maxHealth = 10;
    [SerializeField] private int currentHealth;
    [SerializeField] private Animator animator;
    [SerializeField] private AudioSource damageAudioSource;
    [SerializeField] private bool isDead = false;
    [SerializeField] private bool isHit = false;
    [SerializeField] private BehaviorGraphAgent agent;
    [SerializeField] private NavMeshAgent navMeshAgent;
    [SerializeField] private new Collider collider;
    [SerializeField] private GameObject deathVFXPrefab;
    [SerializeField] private Transform smokeSpawnPoint;
    [SerializeField] private DamageFlash damageFlash;

    //BloodZone / Objective System
    [SerializeField] public GameObject bloodDropObject;
    [SerializeField] public int bloodDropAmount = 1;

    public ObjectPool objectPool;


    private void Awake()
    {
        objectPool = Object.FindFirstObjectByType<ObjectPool>();
    }
    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        damageFlash.FlashRed();

        if (currentHealth <= 0 && !isDead)
        {
            Die();
        }
        else if (!isDead && !isHit)
        {
            StartCoroutine(Hit());
        }
    }

    //BloodZone / Objective System
    public void DropBlood()
    {
        bool killedInsideZone = BloodZone.RegisterKill(gameObject);

        if (killedInsideZone && bloodDropObject != null)
        {
            Vector3 spawnPosition = transform.position;
            if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out RaycastHit hit, 5f))
            {
                spawnPosition = hit.point;
            }

            for (int i = 0; i < bloodDropAmount; i++)
            {
                Instantiate(bloodDropObject, spawnPosition - Vector3.up * 0.5f, bloodDropObject.transform.rotation * Quaternion.Euler(0,0,Random.Range(0f, 360f)));
            }
        }
    }

    private void Die()
    {
        isDead = true;
        animator.SetBool("Death", true);
        agent.enabled = false;
        navMeshAgent.enabled = false;
        collider.enabled = false;
        DropBlood();
        StartCoroutine(DeathCoroutine());
    }

    public void SetPool(ObjectPool pool)
    {
        objectPool = pool;
    }

    public void DeathVFX()
    {
        Instantiate(deathVFXPrefab, smokeSpawnPoint.position, Quaternion.identity);
    }

    public void Despawn()
    {
        if (objectPool != null)
        {
            objectPool.ReturnObject(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator Hit()
    {
        isHit = true;
        int hit = Random.Range(0, 2);
        if (hit == 0)
        {
            animator.SetTrigger("Hit1");
        }
        else if (hit == 1)
        {
            animator.SetTrigger("Hit2");
        }
        else
        {
            animator.SetTrigger("Hit3");
        }
        damageAudioSource.Play();
        yield return new WaitForSeconds(1f);
        isHit = false;
    }

    private IEnumerator DeathCoroutine()
    {
        yield return new WaitForSeconds(10f);
        if (objectPool != null)
        {
            objectPool.ReturnObject(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnEnable()
    {
        currentHealth = maxHealth;
        isDead = false;
        isHit = false;
        animator.SetBool("Death", false);
        agent.enabled = true;
        navMeshAgent.enabled = true;
        collider.enabled = true;
    }
}
