using UnityEngine;
using TMPro; // TextMeshPro namespace
using System.Collections;

public class KeypadController : MonoBehaviour
{
    [Header("Keypad Settings")]
    public SafeInteract linkedSafe;
    public string correctCode = "4713"; // Based on Day 4, Week 1 (7), Day 13

    [Header("UI References")]
    public TextMeshProUGUI displayText;
    
    [Tooltip("The default color of the text (e.g., Green or White)")]
    public Color defaultColor = Color.green;

    [Header("Audio (Optional)")]
    public AudioSource buttonBlip;
    public AudioSource errorBuzzer;
    public AudioSource unlockChime;

    private string currentInput = "";
    private bool isChecking = false;

    void OnEnable()
    {
        // Reset whenever the UI is opened
        currentInput = "";
        isChecking = false;
        if (displayText != null) displayText.color = defaultColor;
        UpdateDisplay();
    }

    // This method will be linked to the UI Buttons
    public void AddDigit(string digit)
    {
        if (currentInput.Length < 4 && !isChecking)
        {
            currentInput += digit;
            UpdateDisplay();
            
            if (buttonBlip != null) buttonBlip.Play();

            // Check the code once 4 digits are entered
            if (currentInput.Length == 4)
            {
                StartCoroutine(CheckCodeRoutine());
            }
        }
    }

    public void ClearDisplay()
    {
        if (isChecking) return;
        currentInput = "";
        UpdateDisplay();
    }

    public void ExitKeypad()
    {
        if (isChecking) return;
        if (linkedSafe != null)
        {
            linkedSafe.CloseKeypad();
        }
    }

    private IEnumerator CheckCodeRoutine()
    {
        isChecking = true;

        if (currentInput == correctCode)
        {
            if (unlockChime != null) unlockChime.Play();
            displayText.color = Color.green;
            displayText.text = "OPEN";
            
            // Wait 0.5 unscaled seconds (since Time.timeScale is 0) before closing
            yield return new WaitForSecondsRealtime(0.5f);
            if (linkedSafe != null) linkedSafe.UnlockSafe();
        }
        else
        {
            if (errorBuzzer != null) errorBuzzer.Play();
            
            // Change text color to red
            displayText.color = Color.red;

            // Wiggle effect
            Vector3 originalPos = displayText.rectTransform.localPosition;
            float wiggleAmount = 10f;

            for (int i = 0; i < 4; i++)
            {
                displayText.rectTransform.localPosition = originalPos + new Vector3(wiggleAmount, 0, 0);
                yield return new WaitForSecondsRealtime(0.05f);
                displayText.rectTransform.localPosition = originalPos - new Vector3(wiggleAmount, 0, 0);
                yield return new WaitForSecondsRealtime(0.05f);
            }
            
            // Return to center and pause briefly so the player sees they were wrong
            displayText.rectTransform.localPosition = originalPos;
            yield return new WaitForSecondsRealtime(0.3f);

            // Reset
            displayText.color = defaultColor;
            currentInput = "";
            UpdateDisplay();
        }

        isChecking = false;
    }

    private void UpdateDisplay()
    {
        // Shows hyphens for missing digits, e.g., "47--"
        if (displayText != null)
        {
            displayText.text = currentInput.PadRight(4, '-');
        }
    }
}