// PlayerController.cs
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Reference to the HealthMechanic component
    private HealthMechanic healthMechanic;

    void Awake()
    {
        // Cache the HealthMechanic component
        healthMechanic = GetComponent<HealthMechanic>();
    }

    // Method to handle zombie attacks
    public void OnZombieAttack(float damage)
    {
        if (healthMechanic != null)
        {
            healthMechanic.TakeDamage(damage);
        }
    }
}
