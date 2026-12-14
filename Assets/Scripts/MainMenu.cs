using UnityEngine;
using TMPro;               // TextMeshPro namespace
using UnityEngine.UI;      // For Button
using System.Collections;  // Needed for IEnumerator

public class FlashingTextController : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text flashingText; // Assign your TextMeshPro text in Inspector
    public Button startButton;    // Assign your Start button in Inspector

    [Header("Flashing Settings")]
    public float flashSpeed = 0.5f; // Seconds between visibility changes

    private Coroutine flashCoroutine;

    void Awake()
    {
        // Ensure references are assigned
        if (flashingText == null)
        {
            Debug.LogError("FlashingTextController: No TMP_Text assigned.");
        }
        if (startButton == null)
        {
            Debug.LogError("FlashingTextController: No Button assigned.");
        }
    }

    void Start()
    {
        // Disable flashing at start
        flashingText.enabled = true;

        // Hook up button click
        if (startButton != null)
        {
            startButton.onClick.AddListener(StartFlashing);
        }
    }

    /// <summary>
    /// Starts the flashing coroutine.
    /// </summary>
    public void StartFlashing()
    {
        // Stop any existing coroutine
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    /// <summary>
    /// Coroutine that toggles text visibility.
    /// </summary>
    private IEnumerator FlashRoutine()
    {
        while (true)
        {
            flashingText.enabled = !flashingText.enabled;
            yield return new WaitForSeconds(flashSpeed);
        }
    }

    /// <summary>
    /// Stops flashing.
    /// </summary>
    public void StopFlashing()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
            flashingText.enabled = true; // Ensure visible
        }
    }
}

