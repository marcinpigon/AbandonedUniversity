using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class SlidingDoor : MonoBehaviour, IInteractable
{
    [Header("Lock Settings")]
    public bool isLocked = false;
    [Tooltip("The specific keycard item required to unlock this door. Leave null if no key is needed but 'isLocked' is true (e.g. broken doors).")]
    public ItemData requiredKeycard;

    [Header("Events")]
    [Tooltip("Fires exactly once when the door is opened for the first time. Great for jump scares or playing audio!")]
    public UnityEvent onFirstOpen;
    private bool hasOpened = false;

    [Header("Door Panels")]
    [Tooltip("The left glass panel to slide open.")]
    public Transform leftPanel;
    [Tooltip("The right glass panel to slide open.")]
    public Transform rightPanel;

    [Header("Door Settings")]
    [Tooltip("The local distance and direction EACH panel moves when opening. E.g., (1.5, 0, 0) slides the Right panel 1.5 on X, and the Left panel -1.5 on X.")]
    public Vector3 slideOffset = new Vector3(1.5f, 0, 0);
    [Tooltip("How long it takes to open/close in seconds")]
    public float animationDuration = 1f;

    private bool isOpen = false;
    private bool isAnimating = false;

    private Vector3 leftClosedPos;
    private Vector3 rightClosedPos;
    private Vector3 leftOpenPos;
    private Vector3 rightOpenPos;

    public string InteractionPrompt
    {
        get
        {
            if (isLocked)
            {
                return "The door is locked. Find a terminal.";
            }

            return isOpen ? "Close Door" : "Open Door";
        }
    }

    void Start()
    {
        // Store the initial positions as the closed state
        if (leftPanel != null)
        {
            leftClosedPos = leftPanel.localPosition;
            leftOpenPos = leftClosedPos - slideOffset; // Slides in the opposite direction
        }

        if (rightPanel != null)
        {
            rightClosedPos = rightPanel.localPosition;
            rightOpenPos = rightClosedPos + slideOffset; // Slides in positive direction
        }
    }

    public void Interact()
    {
        // Don't allow interaction if the door is currently animating
        if (isAnimating || (leftPanel == null && rightPanel == null)) return;

        if (isLocked)
        {
            // Optionally play a "locked door thump" sound here
            Debug.Log("Door is locked. Try the terminal.");
            return; // Cannot proceed
        }

        // Toggle state and animate
        isOpen = !isOpen;

        // Trigger one-time events on first open!
        if (isOpen && !hasOpened)
        {
            hasOpened = true;
            onFirstOpen?.Invoke();
        }

        StartCoroutine(AnimateDoubleDoors(isOpen));
    }

    public void UnlockDoor()
    {
        if (isLocked)
        {
            isLocked = false;
            Debug.Log("Door unlocked via terminal.");
            // Optionally auto-open the door when successfully unlocked
            // isOpen = true;
            // StartCoroutine(AnimateDoubleDoors(true));
        }
    }

    private IEnumerator AnimateDoubleDoors(bool opening)
    {
        isAnimating = true;
        float timeElapsed = 0;

        Vector3 startLeft = leftPanel != null ? leftPanel.localPosition : Vector3.zero;
        Vector3 startRight = rightPanel != null ? rightPanel.localPosition : Vector3.zero;

        Vector3 targetLeft = opening ? leftOpenPos : leftClosedPos;
        Vector3 targetRight = opening ? rightOpenPos : rightClosedPos;

        while (timeElapsed < animationDuration)
        {
            float t = timeElapsed / animationDuration;
            // Smoothly interpolate (use SmoothStep for a more natural sliding ease-in/ease-out)
            t = Mathf.SmoothStep(0f, 1f, t);

            if (leftPanel != null) leftPanel.localPosition = Vector3.Lerp(startLeft, targetLeft, t);
            if (rightPanel != null) rightPanel.localPosition = Vector3.Lerp(startRight, targetRight, t);

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        if (leftPanel != null) leftPanel.localPosition = targetLeft;
        if (rightPanel != null) rightPanel.localPosition = targetRight;

        isAnimating = false;
    }
}