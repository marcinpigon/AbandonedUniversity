using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    private Animator animator;
    private CharacterController controller;

    // Smooth dampening for animations
    public float accelerationSpeed = 10f;
    [Tooltip("Lower = longer slow-down/walk in place. Higher = instant snap to idle.")]
    public float decelerationSpeed = 12f;
    private float currentSpeed = 0f;

    // A multiplier to tune the animation playback speed
    public float animationSpeedMultiplier = 1.0f;

    void Start()
    {
        animator = GetComponent<Animator>();
        // Look up to the parent capsule to find the movement controller
        controller = GetComponentInParent<CharacterController>();
    }

    void Update()
    {
        if (controller == null) return;

        // Calculate how fast the player is currently moving along the ground (ignoring gravity/Y-axis)
        Vector3 horizontalVelocity = new Vector3(controller.velocity.x, 0, controller.velocity.z);
        float targetSpeed = horizontalVelocity.magnitude;

        // Use a faster dampening speed when slowing down to prevent "walking in place"
        float currentSmooth = (targetSpeed > currentSpeed) ? accelerationSpeed : decelerationSpeed;

        // Smoothly transition the speed value so the animation doesn't snap instantly
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * currentSmooth);

        // Send this speed value to the Animator parameter
        animator.SetFloat("Speed", currentSpeed);

        // Adjust the overall animation speed dynamically so the feet match the ground speed
        // The faster the capsule moves, the faster the legs pump!
        if (currentSpeed > 0.1f)
        {
            // Divide by baseline speed to normalize it, then apply your tweak multiplier
            animator.speed = (currentSpeed / 5f) * animationSpeedMultiplier;
        }
        else
        {
            // Reset to normal speed for idle breathing
            animator.speed = 1f;
        }
    }
}