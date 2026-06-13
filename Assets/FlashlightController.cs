using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    [Header("Flashlight Settings")]
    [Tooltip("Add BOTH your main flashlight and your spill light here!")]
    public Light[] flashlights;

    [Tooltip("Sound effect when toggling the flashlight (Optional)")]
    public AudioClip toggleSound;

    [Header("Flashlight Sway Physics")]
    public float swayAmount = 3f;
    public float maxSwayAmount = 10f;
    public float swaySmoothness = 6f;

    [Header("Flashlight Bob Physics (Walking)")]
    public float bobSpeed = 10f;
    public float bobAmountX = 0.05f;
    public float bobAmountY = 0.05f;

    [Header("Battery settings (Optional Resident Evil Mechanic)")]
    public bool useBattery = false;
    public float batteryLife = 100f;
    public float drainRate = 1f;

    private bool isOn = false;
    private AudioSource audioSource;
    private Quaternion initialLocalRotation;
    private Vector3 initialLocalPosition;
    private float bobTimer = 0f;

    void Start()
    {
        // Try to get an audio source if we attached one
        audioSource = GetComponent<AudioSource>();

        // Store the starting rotation and position so we have a base to sway/bob from
        initialLocalRotation = transform.localRotation;
        initialLocalPosition = transform.localPosition;

        // Start with the flashlight off
        SetLightsState(isOn);
    }

    void Update()
    {
        // Toggle Flashlight with 'F' key
        if (Input.GetKeyDown(KeyCode.F))
        {
            ToggleFlashlight();
        }

        // Apply Physics (Sway and Bob) only when walking or looking around
        if (isOn)
        {
            ApplySway();
            ApplyBob();
        }
        else
        {
            // smoothly return to center when off
            transform.localRotation = Quaternion.Slerp(transform.localRotation, initialLocalRotation, swaySmoothness * Time.deltaTime);
            transform.localPosition = Vector3.Lerp(transform.localPosition, initialLocalPosition, swaySmoothness * Time.deltaTime);
        }

        // Optional Battery Drain Logic
        if (useBattery && isOn && batteryLife > 0)
        {
            batteryLife -= drainRate * Time.deltaTime;

            // Dim the lights as battery dies (Optional effect)
            float intensityMultiplier = Mathf.Lerp(0, 1f, batteryLife / 100f);
            foreach (Light l in flashlights)
            {
                if (l != null) l.intensity *= intensityMultiplier;
            }

            if (batteryLife <= 0)
            {
                isOn = false;
                SetLightsState(false);
                PlayClickSound();
            }
        }
    }

    private void ApplyBob()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Are we moving?
        if (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f)
        {
            bobTimer += Time.deltaTime * bobSpeed;
            // Figure-8 walking pattern
            float newX = initialLocalPosition.x + Mathf.Cos(bobTimer / 2) * bobAmountX * 2f;
            float newY = initialLocalPosition.y + Mathf.Sin(bobTimer) * bobAmountY;
            transform.localPosition = new Vector3(newX, newY, initialLocalPosition.z);
        }
        else
        {
            // Reset smoothly when stopped
            bobTimer = 0f;
            transform.localPosition = Vector3.Lerp(transform.localPosition, initialLocalPosition, swaySmoothness * Time.deltaTime);
        }
    }

    private void ApplySway()
    {
        // Get mouse input, invert it to create lag
        float mouseX = -Input.GetAxis("Mouse X") * swayAmount;
        float mouseY = -Input.GetAxis("Mouse Y") * swayAmount;

        // Clamp the values to prevent the flashlight bending too far
        mouseX = Mathf.Clamp(mouseX, -maxSwayAmount, maxSwayAmount);
        mouseY = Mathf.Clamp(mouseY, -maxSwayAmount, maxSwayAmount);

        // Calculate the target rotation based on inverse mouse input
        Quaternion targetRotation = Quaternion.Euler(
            initialLocalRotation.eulerAngles.x + mouseY,
            initialLocalRotation.eulerAngles.y + mouseX,
            initialLocalRotation.eulerAngles.z
        );

        // Smoothly interpolate from current rotation to the target sway rotation
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, swaySmoothness * Time.deltaTime);
    }

    public void ToggleFlashlight()
    {
        // Prevent turning on if battery is dead and we are using battery logic
        if (useBattery && batteryLife <= 0) return;

        isOn = !isOn;
        SetLightsState(isOn);
        PlayClickSound();
    }

    private void SetLightsState(bool state)
    {
        foreach (Light l in flashlights)
        {
            if (l != null) l.enabled = state;
        }
    }

    private void PlayClickSound()
    {
        if (audioSource != null && toggleSound != null)
        {
            audioSource.PlayOneShot(toggleSound);
        }
    }
}