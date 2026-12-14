using NUnit.Framework;
using UnityEngine;

public class ZombieSound : MonoBehaviour
{
    public float hearDistance = 30f;
    private AudioSource audioSource;
    private Transform player;
    private PlayerHealth playerHealth;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
            playerHealth = playerObj.GetComponent<PlayerHealth>();
        }
    }

    void Update()
    {
        // Stop sound if player is missing, disabled, or at 0 health
        if (player == null || !player.gameObject.activeInHierarchy || (playerHealth != null && playerHealth.currentHealth <= 0))
        {
            if (audioSource.isPlaying) audioSource.Stop();
            return;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= hearDistance)
        {
            if (!audioSource.isPlaying) audioSource.Play();
        }
        else
        {
            if (audioSource.isPlaying) audioSource.Stop();
        }
    }
}


