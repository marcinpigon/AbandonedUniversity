using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    // The prompt changes dynamically based on whether the door is open or closed
    public string InteractionPrompt => isOpen ? "Close Door" : "Open Door";

    [Header("Door Settings")]
    [Tooltip("How many degrees the door should swing open")]
    public float openAngle = 90f;
    [Tooltip("How long it takes to open/close in seconds")]
    public float animationDuration = 1f;

    private bool isOpen = false;
    private bool isAnimating = false;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        // Store the initial rotation as the closed state
        closedRotation = transform.localRotation;
        // Calculate the open rotation by adding the openAngle to the Y axis
        openRotation = Quaternion.Euler(transform.localEulerAngles + new Vector3(0, openAngle, 0));
    }

    public void Interact()
    {
        // Don't allow interaction if the door is currently middle of swinging
        if (!isAnimating)
        {
            isOpen = !isOpen; // Toggle the state
            StartCoroutine(AnimateDoor(isOpen ? openRotation : closedRotation));
        }
    }

    // A coroutine allows us to smoothly animate over multiple frames
    private IEnumerator AnimateDoor(Quaternion targetRotation)
    {
        isAnimating = true;
        float timeElapsed = 0;
        Quaternion startRotation = transform.localRotation;

        while (timeElapsed < animationDuration)
        {
            // smoothly interpolate between the starting rotation and the target
            transform.localRotation = Quaternion.Slerp(startRotation, targetRotation, timeElapsed / animationDuration);
            timeElapsed += Time.deltaTime;
            yield return null; // wait for the next frame
        }

        // Ensure it ends perfectly on the target rotation
        transform.localRotation = targetRotation;
        isAnimating = false;
    }
}