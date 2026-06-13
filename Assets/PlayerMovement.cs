using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("The normal forward walking speed")]
    public float walkSpeed = 2.5f; // Slower, RE-style walk
    [Tooltip("The speed when walking backwards")]
    public float backwardsSpeed = 1.0f; // Punish the player for trying to backpedal!

    [Tooltip("Gravity acceleration")]
    public float gravity = -9.81f;

    private CharacterController controller;
    private Vector3 velocity;

    // Allows us to disable movement when the inventory is open
    public bool canMove = true;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Don't process movement if the UI is open (RE style)
        if (!canMove || Time.timeScale == 0) return;

        // 1. Calculate Horizontal Movement
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Determine current speed based on whether we are moving backward
        float currentSpeed = walkSpeed;
        if (z < 0) 
        {
            currentSpeed = backwardsSpeed;
        }

        Vector3 move = transform.right * x + transform.forward * z;

        // 2. Calculate Gravity Physics
        // Reset gravity if we are standing on the floor
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Small downward force to keep grounded
        }

        // Apply gravity over time
        velocity.y += gravity * Time.deltaTime;

        // Combine horizontal movement and vertical gravity into one Move call
        Vector3 finalMove = (move * currentSpeed) + velocity;
        controller.Move(finalMove * Time.deltaTime);
    }
}