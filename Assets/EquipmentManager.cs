using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    public static EquipmentManager Instance { get; private set; }

    [Header("Equipment Settings")]
    public Transform weaponHolder; // Where the gun goes (usually child of the Camera)

    private GameObject currentWeaponObject;
    private WeaponController currentWeaponController;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void EquipWeapon(WeaponData weaponData)
    {
        // 1. Destroy currently held weapon if we have one
        if (currentWeaponObject != null)
        {
            Destroy(currentWeaponObject);
        }

        // 2. Spawn the new weapon model
        if (weaponData.equippedWeaponPrefab != null)
        {
            currentWeaponObject = Instantiate(weaponData.equippedWeaponPrefab, weaponHolder);

            // Reset transforms so it sits perfectly in the hand/camera
            currentWeaponObject.transform.localPosition = Vector3.zero;
            currentWeaponObject.transform.localRotation = Quaternion.identity;

            // 3. Setup the controller data
            currentWeaponController = currentWeaponObject.GetComponent<WeaponController>();
            if (currentWeaponController != null)
            {
                currentWeaponController.currentWeaponData = weaponData;
            }
        }

        Debug.Log($"Equipped {weaponData.itemName}");
    }

    public void UnequipWeapon()
    {
        if (currentWeaponObject != null)
        {
            Destroy(currentWeaponObject);
        }
    }
}