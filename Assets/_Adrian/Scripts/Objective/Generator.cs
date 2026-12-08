using UnityEngine;

public class Generator : MonoBehaviour
{
    [Header("Generator Settings")]
    public bool activated = false;
    public InputHandler playerInputHandler;
    public Renderer buttonRenderer;
    public Light generatorLight;
    public AudioSource generatorAudioSource;

    [Header("BloodZone Requirements")]
    public BloodZone[] requiredBloodZones;


    private void Start()
    {
        if (playerInputHandler == null)
        {
            InputHandler[] handlers = FindObjectsByType<InputHandler>(FindObjectsSortMode.None);

            if (handlers.Length > 0)
            {
                playerInputHandler = handlers[0];
            }
        }

        UpdateGeneratorVisuals();
    }

    private void Update()
    {
        if (!activated)
        {
            UpdateGeneratorVisuals();
        }
    }

    private bool AllBloodZonesComplete()
    {
        if (requiredBloodZones.Length == 0)
        {
            return false;
        }

        foreach (BloodZone zone in requiredBloodZones)
        {
            if (zone == null || !zone.IsComplete())
            {
                Debug.Log("BloodZone not complete: " + (zone != null ? zone.name : "null"));
                return false;
            }
        }

        return true;
    }

    private void UpdateGeneratorVisuals()
    {
        if (AllBloodZonesComplete())
        {
            buttonRenderer.material.SetColor("_BaseColor", Color.yellow);
            generatorLight.color = Color.yellow;
        }
        else
        {
            buttonRenderer.material.SetColor("_BaseColor", Color.red);
            generatorLight.color = Color.red;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || activated)
        {
            return;
        }

        playerInputHandler = other.GetComponentInParent<InputHandler>();

        if (playerInputHandler != null)
        {
            playerInputHandler.OnInteractPerformed += ToggleInteract;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (playerInputHandler != null)
        {
            playerInputHandler.OnInteractPerformed -= ToggleInteract;
            playerInputHandler = null;
        }
    }

    public void ToggleInteract()
    {
        if (activated)
        {
            return;
        }

        if (!AllBloodZonesComplete())
        {
            Debug.Log("All BloodZones must be completed first!");
            return;
        }

        buttonRenderer.material.SetColor("_BaseColor", Color.green);
        generatorLight.color = Color.green;

        activated = true;
        generatorAudioSource.Play();

        GameManager.Instance.IncrementObjectivesDone();
    }

    private void OnDisable()
    {
        if (playerInputHandler != null)
        {
            playerInputHandler.OnInteractPerformed -= ToggleInteract;
        }
    }
}
