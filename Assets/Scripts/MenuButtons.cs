using NUnit.Framework;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    public TMP_Text startGameText;   // Drag 'Start Game' from Hierarchy here
    public float flashDuration = 3f; // Flashes for 3 seconds
    public float flashSpeed = 0.35f; // Slower, cleaner blink speed

    private bool isStarting = false;

    public void StartGame()
    {
        if (!isStarting)
        {
            StartCoroutine(FlashAndLoad());
        }
    }

    IEnumerator FlashAndLoad()
    {
        isStarting = true;
        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            if (startGameText != null)
            {
                startGameText.enabled = !startGameText.enabled;
            }
            yield return new WaitForSeconds(flashSpeed);
            elapsed += flashSpeed;
        }

        if (startGameText != null)
        {
            startGameText.enabled = true;
        }

        SceneManager.LoadScene("SampleScene");
    }
}


