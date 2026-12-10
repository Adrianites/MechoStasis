using UnityEngine;

public class Generator : MonoBehaviour
{
    [Header("Generator Settings")]
    public bool activated = false;
    public InputHandler playerInputHandler;
    public Renderer buttonRenderer;
    public Light[] generatorLights;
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
        Color targetColor;

        if (AllBloodZonesComplete())
        {
            targetColor = Color.yellow;
        }
        else
        {
            targetColor = Color.red;
        }

        buttonRenderer.material.SetColor("_BaseColor", targetColor);

        foreach (Light light in generatorLights)
        {
            if (light != null)
            {
                light.color = targetColor;
            }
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

        foreach (Light light in generatorLights)
        {
            if (light != null)
            {
                light.color = Color.green;
            }
        }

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
