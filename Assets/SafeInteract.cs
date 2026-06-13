using UnityEngine;

public class SafeInteract : MonoBehaviour, IInteractable
{
    [Header("Safe Settings")]
    public string InteractionPrompt => isOpen ? "Empty" : "Examine Safe";
    
    [Tooltip("Drag the Keypad UI Canvas GameObject here")]
    public GameObject keypadUI;

    [Tooltip("Drag the Library Keycard item pickup GameObject here")]
    public GameObject keycardPickup;

    private bool isOpen = false;

    void Start()
    {
        // Ensure UI is hidden and the keycard isn't visible yet
        if (keypadUI != null) keypadUI.SetActive(false);
        if (keycardPickup != null) keycardPickup.SetActive(false);
    }

    public void Interact()
    {
        if (isOpen) return;

        // Show UI
        if (keypadUI != null) keypadUI.SetActive(true);

        // Pause time and unlock cursor for UI interaction
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Force disable the player interaction script while UI is open
        // so you don't accidentally interact with things behind the UI
        PlayerInteract playerInteract = FindObjectOfType<PlayerInteract>();
        if (playerInteract != null) playerInteract.enabled = false;
    }

    public void UnlockSafe()
    {
        isOpen = true;
        
        // Hide UI and resume the game
        CloseKeypad();

        // Reveal the actual interactable item
        if (keycardPickup != null)
        {
            keycardPickup.SetActive(true);
        }
    }

    public void CloseKeypad()
    {
        if (keypadUI != null) keypadUI.SetActive(false);
        
        // Lock cursor back to the center of the screen
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Re-enable player interaction
        PlayerInteract playerInteract = FindObjectOfType<PlayerInteract>();
        if (playerInteract != null) playerInteract.enabled = true;
    }
}
