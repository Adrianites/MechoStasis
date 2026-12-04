using UnityEngine;
public class PressurePlate : MonoBehaviour
{
    public bool isActivated;

    [SerializeField] private Collider rocketCollider;
    [SerializeField] private Animator animator;
    [SerializeField] private LayerMask pickupLayer;

    [SerializeField] private GameObject rocketVFXPrefab;

    void Start()
    {
        if (rocketCollider == null)
            rocketCollider = GetComponent<Collider>();
        
        if (rocketVFXPrefab != null)
        {
            rocketVFXPrefab.SetActive(false);
        }
        
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Pickup"))
        {
            isActivated = true;
            animator.SetBool(AnimStrings.Pressed, true);
            Debug.Log("Pressure plate activated!");

            rocketCollider.enabled = true;
            rocketVFXPrefab.SetActive(true);
        }
    }

    void OnCollisionExit(Collision other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Pickup"))
        {
            isActivated = false;
            animator.SetBool(AnimStrings.Pressed, false);
            Debug.Log("Pressure plate deactivated!");

            rocketCollider.enabled = false;
            rocketVFXPrefab.SetActive(false);
        }
    }

}
