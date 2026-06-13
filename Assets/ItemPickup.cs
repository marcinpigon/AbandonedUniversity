using UnityEngine;

public class ItemPickup : MonoBehaviour, IInteractable
{
    [Tooltip("The data defining what this item actually is.")]
    public ItemData itemData;

    // Use the item's actual name in the prompt!
    public string InteractionPrompt => itemData != null ? $"Take {itemData.itemName}" : "Take Item";

    public void Interact()
    {
        if (itemData == null)
        {
            Debug.LogError("Item Pickup has no ItemData assigned!");
            return;
        }

        // Try to add it to the inventory manager
        bool wasAdded = InventoryManager.Instance.AddItem(itemData);

        if (wasAdded)
        {
            // Successfully added to inventory, remove the 3D object from the world
            Destroy(gameObject);

            // Clear the prompt text so it doesn't get stuck on screen
            if (UIManager.Instance != null)
                UIManager.Instance.SetInteractPrompt(string.Empty);
        }
        else
        {
            // You could show a "Can't carry any more!" message or play a sound here
            if (UIManager.Instance != null)
                UIManager.Instance.SetInteractPrompt("Inventory Full!");
        }
    }
}