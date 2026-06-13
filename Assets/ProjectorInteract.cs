using UnityEngine;

public class ProjectorInteract : MonoBehaviour, IInteractable
{
    [Header("Projector Settings")]
    public string InteractionPrompt => (projectorLight != null && projectorLight.gameObject.activeSelf) ? "Next Slide" : "Turn On Projector";
    
    [Tooltip("The Spotlight for the physical light beam effect")]
    public Light projectorLight;

    [Tooltip("The 3D Plane or Quad on the whiteboard that will display the photos")]
    public MeshRenderer projectionScreen;

    [Tooltip("Drag your slide images here (Set them back to Default Texture Type!)")]
    public Texture2D[] slides;

    [Tooltip("Sound to play when clicking to next slide")]
    public AudioSource clickSound;

    private int currentSlideIndex = -1;

    void Start()
    {
        // Ensure the projector and screen are off initially
        if (projectorLight != null) projectorLight.gameObject.SetActive(false);
        if (projectionScreen != null) projectionScreen.gameObject.SetActive(false);
    }

    public void Interact()
    {
        if (slides == null || slides.Length == 0) return;

        // Turn on if off, otherwise go to next slide
        if (projectorLight != null && !projectorLight.gameObject.activeSelf)
        {
            projectorLight.gameObject.SetActive(true);
            if (projectionScreen != null) projectionScreen.gameObject.SetActive(true);
            currentSlideIndex = 0;
        }
        else
        {
            currentSlideIndex++;
            if (currentSlideIndex >= slides.Length)
            {
                currentSlideIndex = 0; // Loop back
            }
        }

        // Swap the texture on the physical whiteboard screen
        if (projectionScreen != null)
        {
            projectionScreen.material.mainTexture = slides[currentSlideIndex];
        }

        if (clickSound != null)
        {
            clickSound.Play();
        }
    }
}
