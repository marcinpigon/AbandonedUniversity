using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("Inventory Settings")]
    public int maxSlots = 8; // Classic Resident Evil starting inventory size

    [Header("Current Inventory")]
    public List<ItemData> inventoryItems = new List<ItemData>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    // Attempts to add an item. Returns true if successful, false if inventory is full.
    public bool AddItem(ItemData item)
    {
        if (inventoryItems.Count < maxSlots)
        {
            inventoryItems.Add(item);
            Debug.Log($"Picked up: {item.itemName}");
            // TODO: Tell the UI script to update the visuals
            return true;
        }

        Debug.Log("Inventory Full!");
        return false;
    }

    public void RemoveItem(ItemData item)
    {
        if (inventoryItems.Contains(item))
        {
            inventoryItems.Remove(item);
            Debug.Log($"Removed: {item.itemName}");
            // TODO: Tell the UI script to update the visuals
        }
    }
}