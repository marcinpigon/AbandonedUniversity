using UnityEngine;
using TMPro; // TextMeshPro is Unity's standard UI text system

public class UIManager : MonoBehaviour
{
    // A simple Singleton so other scripts (like PlayerInteract) can easily access it
    public static UIManager Instance { get; private set; }

    [Header("UI Elements")]
    [Tooltip("The text component that displays 'E to Examine', etc.")]
    public TextMeshProUGUI promptText;

    [Tooltip("The crosshair image in the center of the screen.")]
    public GameObject crosshair;

    private void Awake()
    {
        // Enforce the Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Ensure the prompt and crosshair are hidden when the game starts
        SetInteractPrompt(string.Empty);
    }

    // Call this method passing the string to show, or an empty string to hide it
    public void SetInteractPrompt(string prompt)
    {
        bool hasPrompt = !string.IsNullOrEmpty(prompt);

        if (promptText != null)
        {
            promptText.text = prompt;

            // Activate the text object only if there is a prompt to show
            promptText.gameObject.SetActive(hasPrompt);
        }

        // Show the crosshair ONLY when looking at an interactable object
        if (crosshair != null)
        {
            crosshair.SetActive(hasPrompt);
        }
    }
}