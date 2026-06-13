using UnityEngine;

public class KeycardTerminal : MonoBehaviour, IInteractable
{
    [Header("Terminal Settings")]
    [Tooltip("The ID or scriptable object of the keycard needed.")]
    public ItemData requiredKeycard;

    [Tooltip("The door this terminal is connected to.")]
    public SlidingDoor connectedDoor;

    [Header("Visuals (Optional)")]
    [Tooltip("Material to change to when unlocked (e.g. Red to Green light)")]
    public MeshRenderer indicatorLight;
    public Material lockedMaterial;
    public Material unlockedMaterial;

    private bool isUnlocked = false;

    public string InteractionPrompt
    {
        get
        {
            if (isUnlocked)
            {
                return string.Empty; // Return empty string so no prompt shows
            }

            return requiredKeycard != null
                ? $"Swipe {requiredKeycard.itemName}"
                : "Swipe Keycard";
        }
    }

    private void Start()
    {
        if (indicatorLight != null && lockedMaterial != null)
        {
            indicatorLight.material = lockedMaterial;
        }
    }

    public void Interact()
    {
        if (isUnlocked)
        {
            Debug.Log("Terminal is already unlocked.");
            return;
        }

        if (requiredKeycard != null && InventoryManager.Instance.inventoryItems.Contains(requiredKeycard))
        {
            Debug.Log($"Access granted with {requiredKeycard.itemName}");
            isUnlocked = true;

            // Unlock the connected door
            if (connectedDoor != null)
            {
                connectedDoor.UnlockDoor();
            }

            // Update visual indicator
            if (indicatorLight != null && unlockedMaterial != null)
            {
                indicatorLight.material = unlockedMaterial;
            }

            // Note: You could also play a happy beep sound effect here using Unity's built-in AudioSource
        }
        else
        {
            Debug.Log("Access denied. Missing or incorrect keycard.");
            // Note: Play an error buzz sound effect here
        }
    }
}