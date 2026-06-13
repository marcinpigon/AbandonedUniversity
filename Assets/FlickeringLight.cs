using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class FlickeringLight : MonoBehaviour
{
    [Header("Flicker Settings")]
    public float minIntensity = 0f;
    public float maxIntensity = 1.5f;
    
    [Tooltip("How fast the light flickers. Lower is faster.")]
    public float minFlickerSpeed = 0.05f;
    public float maxFlickerSpeed = 0.3f;

    [Header("Audio (Optional)")]
    [Tooltip("Add a buzzing or electric sparking sound here")]
    public AudioSource electricBuzz;

    private Light targetLight;

    void Start()
    {
        targetLight = GetComponent<Light>();
        if (electricBuzz != null)
        {
            electricBuzz.loop = true;
            electricBuzz.Play();
        }
        StartCoroutine(FlickerRoutine());
    }

    private IEnumerator FlickerRoutine()
    {
        while (true)
        {
            // Randomize intensity
            float newIntensity = Random.Range(minIntensity, maxIntensity);
            targetLight.intensity = newIntensity;

            // Optional: modulate audio volume with the light intensity
            if (electricBuzz != null)
            {
                electricBuzz.volume = newIntensity / maxIntensity; 
            }

            // Wait a random fraction of a second before the next flicker
            yield return new WaitForSeconds(Random.Range(minFlickerSpeed, maxFlickerSpeed));
        }
    }
}