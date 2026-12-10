using UnityEngine;
using System.Collections;

public class PressurePlate : MonoBehaviour
{
    [Header("Pressure Plate Settings")]
    [SerializeField] private Collider rocketCollider;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject rocketVFXPrefab;
    [SerializeField] private GameObject activationEffect;
    public float disablePickupDelay = 1f;

    public bool isActivated;

    [Header("Audio")]
    public AudioSource PressurePlateAudioSource;
    public AudioSource RocketSoundAudioSource;

    private void Start()
    {
        rocketCollider.enabled = false;
        rocketVFXPrefab.SetActive(false);
        activationEffect.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Pickup"))
        {
            ActivatePlate();
            StartCoroutine(DisablePickup(other, disablePickupDelay));
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Pickup"))
        {
            DeactivatePlate();
        }
    }

    private void ActivatePlate()
    {
        isActivated = true;

        animator.SetBool(AnimStrings.Pressed, true);
        PressurePlateAudioSource.Play();
        rocketCollider.enabled = true;
        rocketVFXPrefab.SetActive(true);
        RocketSoundAudioSource.Play();
        activationEffect.SetActive(true);

        Debug.Log("Pressure plate activated!");
    }

    private void DeactivatePlate()
    {
        isActivated = false;

        animator.SetBool(AnimStrings.Pressed, false);
        rocketCollider.enabled = false;
        rocketVFXPrefab.SetActive(false);
        activationEffect.SetActive(false);

        Debug.Log("Pressure plate deactivated!");
    }

    public IEnumerator DisablePickup(Collider other, float duration)
    {
        yield return new WaitForSeconds(duration);

        if (other != null)
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.isKinematic = false;
            }

            other.gameObject.layer = LayerMask.NameToLayer("Default");
        }
    }
}
