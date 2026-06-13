using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactRange = 3f;
    // Optional: We can add a LayerMask here later to only raycast against interactable layers for better performance
    // public LayerMask interactableLayer; 

    void Update()
    {
        // Draw a ray from the current position (usually attached to the Main Camera) forward
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hitInfo;

        bool hitInteractable = false;

        // Perform the raycast
        if (Physics.Raycast(ray, out hitInfo, interactRange))
        {
            // Try to get the IInteractable component from the hit object or perfectly structured parents
            IInteractable interactable = hitInfo.collider.GetComponentInParent<IInteractable>();

            if (interactable != null)
            {
                hitInteractable = true;

                // Show the UI prompt
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.SetInteractPrompt(interactable.InteractionPrompt);
                }

                // Check for input (using the default 'E' key for interaction)
                if (Input.GetKeyDown(KeyCode.E))
                {
                    interactable.Interact();
                }
            }
        }

        // If we didn't hit an interactable object this frame, clear the prompt
        if (!hitInteractable && UIManager.Instance != null)
        {
            UIManager.Instance.SetInteractPrompt(string.Empty);
        }
    }
}