using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class PlayerRespawn : MonoBehaviour
{
    public static bool reachedCarCheckpoint = false;

    [Header("Spawn & Checkpoint")]
    public Transform startSpawnPoint; // Drag "SpawnPoint Beginning3" here
    public Transform carSpawnPoint;   // Drag "SpawnPoint Car Section" here
    private CharacterController controller;
    private bool isDead = false;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip gameOverSound;    // Sound when hit by a CAR
    public AudioClip zombieDeathSound; // Sound when killed by a ZOMBIE
    public AudioSource backgroundMusic;

    [Header("Game Over Video UI")]
    public GameObject gameOverRawImage;
    public VideoPlayer gameOverVideo;
    public PlayerHealth healthBarScript;
    public float respawnDelay = 3.0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (healthBarScript == null)
        {
            healthBarScript = FindFirstObjectByType<PlayerHealth>();
        }

        if (gameOverRawImage != null)
        {
            gameOverRawImage.SetActive(false);
        }

        Transform targetSpawn = (reachedCarCheckpoint && carSpawnPoint != null) ? carSpawnPoint : startSpawnPoint;
        if (targetSpawn != null)
        {
            if (controller != null) controller.enabled = false;
            transform.position = new Vector3(targetSpawn.position.x, targetSpawn.position.y + 5.0f, targetSpawn.position.z);
            if (controller != null) controller.enabled = true;
        }
    }

    // Hit by a CAR -> restarts stage at Car Spawn Point
    public void TriggerGameOver()
    {
        if (!isDead)
        {
            reachedCarCheckpoint = true;
            StartCoroutine(HandleDeath(gameOverSound));
        }
    }

    // Killed by a ZOMBIE -> ALWAYS restarts stage at Start Spawn Point!
    public void TriggerZombieGameOver()
    {
        if (!isDead)
        {
            reachedCarCheckpoint = false;
            StartCoroutine(HandleDeath(zombieDeathSound));
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Car") && !isDead)
        {
            TriggerGameOver();
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Car") && !isDead)
        {
            TriggerGameOver();
        }
    }

    IEnumerator HandleDeath(AudioClip soundToPlay)
    {
        isDead = true;

        if (backgroundMusic != null)
        {
            backgroundMusic.Pause();
        }

        if (healthBarScript != null)
        {
            healthBarScript.enabled = false;
        }

        if (audioSource != null && soundToPlay != null)
        {
            audioSource.PlayOneShot(soundToPlay);
        }

        if (gameOverRawImage != null)
        {
            gameOverRawImage.SetActive(true);
        }
        if (gameOverVideo != null)
        {
            gameOverVideo.Stop();
            gameOverVideo.time = 0;
            gameOverVideo.Play();
        }

        yield return new WaitForSeconds(respawnDelay);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
