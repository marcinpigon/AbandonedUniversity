using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject inventoryPanel; // The transparent dark background screen
    public Transform itemsParent;     // The grid that holds the slots
    public GameObject slotPrefab;     // The UI slot template we will create

    private InventorySlot[] slots;
    private bool isUIOpen = false;

    void Start()
    {
        // Dynamically create exactly as many slots as InventoryManager allows (Default 8)
        int maxSlots = InventoryManager.Instance.maxSlots;
        slots = new InventorySlot[maxSlots];

        for (int i = 0; i < maxSlots; i++)
        {
            GameObject newSlot = Instantiate(slotPrefab, itemsParent);
            slots[i] = newSlot.GetComponent<InventorySlot>();
        }

        // Hide the inventory only after creating the slots so the Grid Layout Group can calculate their positions correctly.
        inventoryPanel.SetActive(false);
    }

    void Update()
    {
        // Toggle the inventory ON and OFF with the Tab key
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleInventory();
        }
    }

    public void ToggleInventory()
    {
        isUIOpen = !isUIOpen;
        inventoryPanel.SetActive(isUIOpen);

        if (isUIOpen)
        {
            UpdateUI();

            // Resident Evil style: Pause the game when looking at the inventory!
            Time.timeScale = 0f;

            // Unlock the mouse so we can click on items
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            // Resume the game
            Time.timeScale = 1f;

            // Relock the mouse to continue playing in first-person
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void UpdateUI()
    {
        var items = InventoryManager.Instance.inventoryItems;

        // Loop through all UI slots
        for (int i = 0; i < slots.Length; i++)
        {
            if (i < items.Count)
            {
                slots[i].AddItem(items[i]); // Fill slot with item
            }
            else
            {
                slots[i].ClearSlot(); // Make slot empty
            }
        }
    }
}