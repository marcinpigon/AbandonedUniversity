using UnityEngine;

public class EnvironmentLightingManager : MonoBehaviour
{
    [Header("Global Atmosphere")]
    [Tooltip("The ambient color of areas without direct light. Use a very dark desaturated blue/grey for horror.")]
    public Color ambientColor = new Color(0.05f, 0.05f, 0.1f);
    
    [Tooltip("Enable thick, creeping fog to obscure distant horrors and limit visibility.")]
    public bool enableFog = true;
    public Color fogColor = Color.black;

    [Header("Camera & Fog Tweaks")]
    [Tooltip("Automatically changes the main camera background to match fog, hiding the skybox completely.")]
    public bool matchCameraBackgroundToFog = true;
    [Tooltip("The exact distance where darkness completely swallows the hallway.")]
    public float maxVisibleDistance = 30f;

    void Start()
    {
        // Force the Built-in RP to ignore the bright Skybox for ambient calculations
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = ambientColor;

        // Apply Horror Fog
        RenderSettings.fog = enableFog;
        RenderSettings.fogColor = fogColor;
        // FogMode.Linear is much better for localized lighting than Exponential modes.
        // It provides a clear zone right around the player and creates a harsh hard limit.
        RenderSettings.fogMode = FogMode.Linear; 
        RenderSettings.fogStartDistance = 5f; // Clear visibility near the player/lights
        RenderSettings.fogEndDistance = maxVisibleDistance; 

        // Sync Camera to complete the illusion of infinite darkness
        if (matchCameraBackgroundToFog && Camera.main != null)
        {
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = fogColor;
            Camera.main.farClipPlane = maxVisibleDistance;
        }
    }
}