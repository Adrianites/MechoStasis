
using UnityEngine;
using System.Collections;

public class ElevatorMovement : MonoBehaviour
{
    public float moveHeight = 10f;
    public float moveSpeed = 2f;

    private bool isMoving = false;
    private bool hasMoved = false;

    public ElevatorDoor doorController;
    public AudioSource elevatorAudio;
    public AudioSource ElevatorSiren;

    public void MoveUp()
    {
        if (!isMoving && !hasMoved)
        {
            doorController.OpenDoors();
            StartCoroutine(MoveElevator());
        }
    }

    IEnumerator MoveElevator()
    {
        isMoving = true;

        elevatorAudio .Play();
        ElevatorSiren.Play();
        
        Vector3 targetPosition = transform.position
            + Vector3.up * moveHeight;

        while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = targetPosition;

        isMoving = false;
        hasMoved = true;
    }
}
