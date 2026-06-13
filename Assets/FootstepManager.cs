using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FootstepManager : MonoBehaviour
{
    [Header("Footstep Settings")]
    public AudioClip[] concreteSteps;
    public AudioClip[] woodSteps;

    [Tooltip("How fast the player must move before footsteps trigger")]
    public float baseStepSpeed = 0.5f;

    [Tooltip("Volume multiplier for steps")]
    [Range(0f, 1f)]
    public float stepVolume = 0.5f;

    private CharacterController controller;
    private AudioSource audioSource;
    private float stepTimer = 0f;

    void Start()
    {
        // Get the controller from the parent capsule!
        controller = GetComponentInParent<CharacterController>();
        audioSource = GetComponent<AudioSource>();

        // Optimize the audio source for 3D/First Person
        audioSource.spatialBlend = 1f; // 3D sound
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        // Wait for animation events instead of using the timer
    }

    // This method will be called directly by the Animation Events on your walking animations
    public void StepEvent()
    {
        // Only play footstep if we are actually touching the ground
        if (controller.isGrounded)
        {
            PlayFootstep();
        }
    }

    private void PlayFootstep()
    {
        // Default to concrete if we don't have a floor detection system yet
        AudioClip[] currentSurfaceClips = concreteSteps;

        // Basic safety check
        if (currentSurfaceClips == null || currentSurfaceClips.Length == 0) return;

        // Pick a random clip from the array to prevent the "machine gun" repeating sound effect
        int randomIndex = Random.Range(0, currentSurfaceClips.Length);
        AudioClip clipToPlay = currentSurfaceClips[randomIndex];

        // Slightly random pitch makes the same 3 clips sound like 20 different clips!
        audioSource.pitch = Random.Range(0.9f, 1.1f);

        // Play the sound
        audioSource.PlayOneShot(clipToPlay, stepVolume);
    }
}