
using UnityEngine;
using System.Collections;

public class ElevatorDoor : MonoBehaviour
{
    public Transform leftDoor;
    public Transform rightDoor;

    public float slideDistance = 1.5f;
    public float openSpeed = 2f;

    public AudioSource ElevatorDoorAudio;

    private Vector3 leftClosedPosition;
    private Vector3 rightClosedPosition;

    private bool doorsOpening = false;

    void Start()
    {
        leftClosedPosition = leftDoor.localPosition;
        rightClosedPosition = rightDoor.localPosition;
    }

    public void OpenDoors()
    {
        if (!doorsOpening)
        {
            StartCoroutine(SlideDoorsOpen());
        }
    }

    IEnumerator SlideDoorsOpen()
    {
        doorsOpening = true;

        ElevatorDoorAudio.Play();

        Vector3 leftOpenPosition =
            leftClosedPosition + Vector3.left * slideDistance;

        Vector3 rightOpenPosition =
            rightClosedPosition + Vector3.right * slideDistance;

        while (Vector3.Distance(leftDoor.localPosition, leftOpenPosition) > 0.01f ||
               Vector3.Distance(rightDoor.localPosition, rightOpenPosition) > 0.01f)
        {
            leftDoor.localPosition = Vector3.MoveTowards(
                leftDoor.localPosition,
                leftOpenPosition,
                openSpeed * Time.deltaTime
            );

            rightDoor.localPosition = Vector3.MoveTowards(
                rightDoor.localPosition,
                rightOpenPosition,
                openSpeed * Time.deltaTime
            );

            yield return null;
        }

        leftDoor.localPosition = leftOpenPosition;
        rightDoor.localPosition = rightOpenPosition;
    }
}
