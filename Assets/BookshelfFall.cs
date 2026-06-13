using UnityEngine;

public class BookshelfFall : MonoBehaviour
{
    [Header("Bookshelf Settings")]
    [Tooltip("Check this if you want the bookshelf to physically fall due to gravity")]
    public bool usePhysics = true;
    
    [Tooltip("The Rigidbody component on this bookshelf")]
    public Rigidbody bookshelfRigidbody;

    [Tooltip("Reference to the zombie AI")]
    public EnemyZombie zombie;

    [Header("Trigger Settings")]
    [Tooltip("Distance the player must be from the zombie for the trigger to activate")]
    public float triggerDistance = 5f;

    [Header("Push Settings")]
    [Tooltip("How hard to push the bookshelf so it tips over")]
    public float pushForce = 5f;
    [Tooltip("Direction to push the bookshelf (usually forward or backward)")]
    public Vector3 pushDirection = Vector3.forward;

    private bool hasTriggered = false;
    private Collider triggerCollider;

    void Start()
    {
        // Get the trigger collider and the rigidbody
        triggerCollider = GetComponent<Collider>();
        if (triggerCollider == null) triggerCollider = GetComponentInChildren<Collider>();

        if (bookshelfRigidbody == null)
            bookshelfRigidbody = GetComponent<Rigidbody>();

        // Auto-find the zombie if not assigned
        if (zombie == null)
            zombie = FindObjectOfType<EnemyZombie>();

        // Make sure this object has a trigger collider for detection
        if (triggerCollider != null)
            triggerCollider.isTrigger = true;

        // If using physics, the rigidbody should start as kinematic (not falling)
        if (usePhysics && bookshelfRigidbody != null)
        {
            bookshelfRigidbody.isKinematic = true;
        }
    }

    void OnTriggerStay(Collider other)
    {
        // Check if this is the player
        if (hasTriggered || other.CompareTag("Player") == false)
            return;

        if (zombie == null)
            return;

        // Get the player
        Transform player = other.transform;
        float distanceToZombie = Vector3.Distance(player.position, zombie.transform.position);

        // If the zombie is close to the player while they're in this zone, trigger the fall!
        if (distanceToZombie <= triggerDistance)
        {
            TriggerFall();
        }
    }

    private void TriggerFall()
    {
        hasTriggered = true;

        if (usePhysics && bookshelfRigidbody != null)
        {
            // Enable physics so it falls
            bookshelfRigidbody.isKinematic = false;
            
            // Push it over so it tips!
            // We use transform.TransformDirection to push it locally (e.g. its own "forward")
            Vector3 forceDir = transform.TransformDirection(pushDirection);
            bookshelfRigidbody.AddForce(forceDir * pushForce, ForceMode.Impulse);
            
            // Give it a tiny bit of angular velocity (spin) to help it tip past its center of gravity
            bookshelfRigidbody.maxAngularVelocity = 10f;
            bookshelfRigidbody.AddRelativeTorque(Vector3.right * pushForce, ForceMode.Impulse);
        }

        // Optional: Play a crash sound
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
            audioSource.Play();

        Debug.Log("Bookshelf falling to block the player's path!");
    }
}
