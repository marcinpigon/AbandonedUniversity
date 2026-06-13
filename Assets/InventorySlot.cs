using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems; // Required for clicking UI elements

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    [Tooltip("The Image component that displays the item's sprite.")]
    public Image icon;

    private ItemData currentItem;

    public void AddItem(ItemData item)
    {
        currentItem = item;

        // If the item data has an icon, show it!
        if (item.icon != null)
        {
            icon.sprite = item.icon;
            icon.enabled = true;
        }
        else
        {
            Debug.LogWarning($"Item {item.itemName} has no icon assigned in its ItemData!");
        }
    }

    public void ClearSlot()
    {
        currentItem = null;
        icon.sprite = null;
        icon.enabled = false;
    }

    // This triggers when the player clicks on this specific slot in the menu
    public void OnPointerClick(PointerEventData eventData)
    {
        if (currentItem != null)
        {
            // Left click to Equip/Use
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                // Check if the item is a weapon using the powerful 'as' keyword
                WeaponData weapon = currentItem as WeaponData;

                if (weapon != null)
                {
                    // It IS a weapon! Tell the manager to hold it.
                    EquipmentManager.Instance.EquipWeapon(weapon);

                    // Automatically close the inventory when equipped
                    FindObjectOfType<InventoryUI>()?.ToggleInventory();
                }
                else if (currentItem.isConsumable)
                {
                    // Handle healing (e.g., Green Herb) here later
                    Debug.Log($"Used consumable: {currentItem.itemName}");
                }
            }
        }
    }
}