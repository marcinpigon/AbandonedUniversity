// DrawerMechanism.cs
using UnityEngine;

public class DrawerMechanism : MonoBehaviour
{
    // Expose these fields in the Unity Inspector
    [SerializeField] private Transform drawer; // The transform of the drawer object
    [SerializeField] private float openPosition = 0f; // Position when the drawer is open
    [SerializeField] private float closedPosition = -1f; // Position when the drawer is closed
    [SerializeField] private float animationSpeed = 2f; // Speed of the opening and closing animation

    private Vector3 targetPosition;

    void Start()
    {
        // Initialize the target position to the closed position
        targetPosition = new Vector3(drawer.position.x, closedPosition, drawer.position.z);
    }

    public void OpenDrawer()
    {
        // Set the target position to the open position
        targetPosition = new Vector3(drawer.position.x, openPosition, drawer.position.z);
    }

    public void CloseDrawer()
    {
        // Set the target position to the closed position
        targetPosition = new Vector3(drawer.position.x, closedPosition, drawer.position.z);
    }

    void Update()
    {
        // Move the drawer towards the target position at a constant speed
        drawer.position = Vector3.MoveTowards(drawer.position, targetPosition, animationSpeed * Time.deltaTime);
    }
}
