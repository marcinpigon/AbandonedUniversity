using UnityEngine;

public class TestInteractable : MonoBehaviour, IInteractable
{
    // Make the prompt customizable in the Unity Inspector
    [SerializeField] private string prompt = "Examine Object";

    // Implement the interface property
    public string InteractionPrompt => prompt;

    // Implement the interface method
    public void Interact()
    {
        Debug.Log($"You interacted with: {gameObject.name}");

        // As a visual test, let's change the color to red when interacted with
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Color.red;
        }
    }
}