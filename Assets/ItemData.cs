using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    [Header("Item Details")]
    public string itemName;
    [TextArea(3, 5)]
    public string description;
    
    [Header("Visuals")]
    public Sprite icon; // For the 2D inventory menu later
    public GameObject dropPrefab; // For when you drop it back into the world

    [Header("Resident Evil Specifics")]
    public bool isConsumable;
    public bool isExamineable; // Most RE items can be rotated and examined
    // public int slotsRequired = 1; // If you want some items to take up 2 slots later!
}