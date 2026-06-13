// HealthMechanic.cs
using UnityEngine;

public class HealthMechanic : MonoBehaviour
{
    // Expose health value for tuning in Unity Inspector
    [SerializeField] private float health = 100f; // Default health value

    // Method to handle damage from zombie attacks
    public void TakeDamage(float damage)
    {
        if (health > 0)
        {
            health -= damage;
            Debug.Log("Player took " + damage + " damage. Remaining health: " + health);
        }
        else
        {
            Debug.Log("Player has been defeated!");
        }
    }

    // Method to check if the player is still alive
    public bool IsAlive()
    {
        return health > 0;
    }
}
