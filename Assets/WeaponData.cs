using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon", menuName = "Inventory/Weapon")]
public class WeaponData : ItemData // Inherits from ItemData so it can go in the inventory!
{
    [Header("Weapon Stats")]
    public float damage = 10f;
    public float range = 50f;
    public float fireRate = 0.5f; // Time between shots
    public int maxAmmo = 10;

    [Header("Weapon Configuration")]
    public GameObject equippedWeaponPrefab; // The 3D model to spawn in the player's hands when equipped
}