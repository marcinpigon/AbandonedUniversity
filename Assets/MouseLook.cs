using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Look Settings")]
    [Tooltip("If it's too fast now, try lowering these to between 1 and 5")]
    public float mouseSensitivityX = 2f;
    [Tooltip("Usually set slightly lower than X to feel natural")]
    public float mouseSensitivityY = 1.5f;

    [Header("Heaviness & Weight")]
    [Tooltip("Lower value = heavier feeling. Higher value = snappy fast turning.")]
    public float lookSmoothness = 20f;

    [Tooltip("Maximum degrees the player can turn per second. Prevents 180 snap-flicks.")]
    public float maxTurnSpeed = 120f;

    [Tooltip("Drag the parent Player capsule object here")]
    public Transform playerBody;

    // We store the target rotations to never "lose" mouse inputs
    private float targetXRotation = 0f;
    private float targetYRotation = 0f;

    // We store the current smoothed rotations to calculate deltas
    private float currentXRotation = 0f;
    private float currentYRotation = 0f;

    // Velocities for SmoothDamp
    private float xRotationVelocity;
    private float yRotationVelocity;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        // Align our internal state with whatever rotation we start at
        if (playerBody != null)
        {
            targetYRotation = playerBody.eulerAngles.y;
            currentYRotation = playerBody.eulerAngles.y;
        }
    }

    void Update()
    {
        // Don't process mouse look if the UI is open (game is paused)
        if (Time.timeScale == 0) return;

        // 1. Get raw, frame-independent mouse movement
        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivityX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivityY;

        // 2. Accumulate the target rotations (so we don't drop fast flicks)
        targetYRotation += mouseX;
        
        targetXRotation -= mouseY;
        targetXRotation = Mathf.Clamp(targetXRotation, -90f, 90f);

        // 3. Smoothly move the camera towards the target, honoring maxTurnSpeed
        // Convert our lookSmoothness into a "smooth time" roughly 0.05s - 0.2s
        float smoothTime = 1f / Mathf.Max(lookSmoothness, 0.1f);

        // Smoothly step the X (Camera Pitch)
        currentXRotation = Mathf.SmoothDamp(
            currentXRotation, 
            targetXRotation, 
            ref xRotationVelocity, 
            smoothTime, 
            maxTurnSpeed, 
            Time.deltaTime
        );

        // Smoothly step the Y (Player Yaw) without Angle wrapping limitations
        float newYRotation = Mathf.SmoothDamp(
            currentYRotation, 
            targetYRotation, 
            ref yRotationVelocity, 
            smoothTime, 
            maxTurnSpeed, 
            Time.deltaTime
        );

        // 4. Apply the rotations securely
        // Rotate the camera up and down
        transform.localRotation = Quaternion.Euler(currentXRotation, 0f, 0f);

        // Rotate the ENTIRE player capsule based on how much the Y smoothed value moved this frame
        if (playerBody != null)
        {
            float deltaY = newYRotation - currentYRotation;
            playerBody.Rotate(Vector3.up * deltaY);
        }
        
        // Update our tracker
        currentYRotation = newYRotation;
    }
}