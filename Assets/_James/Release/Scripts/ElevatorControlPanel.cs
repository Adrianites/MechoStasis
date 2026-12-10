
using UnityEngine;
using UnityEngine.InputSystem;

public class ElevatorControlPanel : MonoBehaviour
{
    public ElevatorMovement elevator;
    //public GameObject interactionText;

    private bool playerNearby = false;
    private bool usedElevator = false;

    void Start()
    {
        //interactionText.SetActive(false);
    }

    void Update()
    {
        if (playerNearby && !usedElevator && Keyboard.current != null)
        {
            if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                elevator.MoveUp();

                usedElevator = true;
                //interactionText.SetActive(false);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !usedElevator)
        {
            playerNearby = true;
            //interactionText.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            //interactionText.SetActive(false);
        }
    }
}
