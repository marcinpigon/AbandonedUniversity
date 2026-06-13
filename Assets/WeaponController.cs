using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon Settings")]
    public WeaponData currentWeaponData;
    public int currentAmmo;
    
    [Header("Effects")]
    public ParticleSystem muzzleFlash;
    public AudioClip gunShotSound;
    private AudioSource audioSource;
    
    private float nextTimeToFire = 0f;
    private Camera fpsCam;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        fpsCam = Camera.main;
        
        if (currentWeaponData != null)
        {
            currentAmmo = currentWeaponData.maxAmmo;
        }
    }

    void Update()
    {
        // Require Right-Click to Aim, Left-Click to Shoot (Classic RE style)
        if (Input.GetButton("Fire2")) // Right Click
        {
            // Show crosshair when aiming
            if (UIManager.Instance != null && UIManager.Instance.crosshair != null)
            {
                UIManager.Instance.crosshair.SetActive(true);
            }

            if (Input.GetButtonDown("Fire1") && Time.time >= nextTimeToFire) // Left Click
            {
                if (currentAmmo > 0)
                {
                    nextTimeToFire = Time.time + currentWeaponData.fireRate;
                    Shoot();
                }
                else
                {
                    // Play empty click sound here
                    Debug.Log("Out of ammo!");
                }
            }
        }
        else
        {
            // Hide crosshair when not aiming (unless looking at an interactable, handled by PlayerInteract)
            // We rely on PlayerInteract to manage the crosshair default state when not aiming.
        }
    }

    void Shoot()
    {
        currentAmmo--;
        
        // Play visual/audio effects
        if (muzzleFlash != null) muzzleFlash.Play();
        if (audioSource != null && gunShotSound != null) audioSource.PlayOneShot(gunShotSound);

        // Raycast shooting mechanics
        RaycastHit hit;
        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, currentWeaponData.range))
        {
            Debug.Log($"Shot hit: {hit.transform.name}");
            
            // Here is where you would get an EnemyHealth component and deal damage
            // EnemyHealth target = hit.transform.GetComponent<EnemyHealth>();
            // if (target != null) target.TakeDamage(currentWeaponData.damage);
            
            // Optional: Spawn bullet hole decal at hit.point
        }
    }
}