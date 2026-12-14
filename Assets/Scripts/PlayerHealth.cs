using System.Collections;

using System.Collections.Generic;

using UnityEngine;



public class PlayerHealth : MonoBehaviour

{

    public float maxHealth = 500f;

    public float currentHealth;

    public Transform spawnPoint;

    public float spawnHeightOffset = 5f;

    public GameObject gameOverUI;

    public AudioClip deathSound;

    public AudioClip gameOverSound;

    public float respawnDelay = 4f;



    private CharacterController controller;

    private Texture2D boxTex;

    private bool isDyingToZombies = false;



    void Awake()

    {

        boxTex = new Texture2D(1, 1);

        boxTex.SetPixel(0, 0, Color.white);

        boxTex.Apply();

    }



    void Start()

    {

        currentHealth = maxHealth;

        controller = GetComponent<CharacterController>();

        if (gameOverUI == null)

        {

            foreach (Canvas c in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))

            {

                if (c != null && c.name.ToLower().Contains("gameover")) { gameOverUI = c.gameObject; break; }

            }

        }

    }



    public void TakeDamage(float amount)

    {

        if (CarCollisionHandler.IsPlayerDead || isDyingToZombies || TutorialManager.IsTutorialActive) return;



        currentHealth -= amount;

        if (currentHealth <= 0f)

        {

            currentHealth = 0f;

            StartCoroutine(HandleZombieDeath());

        }

    }



    IEnumerator HandleZombieDeath()

    {

        isDyingToZombies = true;

        CarCollisionHandler.IsPlayerDead = true;



        List<MonoBehaviour> disabledScripts = new List<MonoBehaviour>();

        foreach (MonoBehaviour mb in GetComponentsInChildren<MonoBehaviour>())

        {

            if (mb != null && mb.enabled && !(mb is PlayerHealth) && !(mb is ZombiePointGate) && !(mb is PlayerDash))

            {

                mb.enabled = false;

                disabledScripts.Add(mb);

            }

        }



        List<AudioSource> pausedSources = new List<AudioSource>();

        foreach (AudioSource src in FindObjectsByType<AudioSource>())

        {

            if (src != null && src.isPlaying) { src.Pause(); pausedSources.Add(src); }

        }



        GameObject sfxObj = new GameObject("ZombieGameOverAudio");

        AudioSource sfx = sfxObj.AddComponent<AudioSource>();

        sfx.spatialBlend = 0f;

        if (deathSound != null) sfx.PlayOneShot(deathSound);

        if (gameOverSound != null) { sfx.clip = gameOverSound; sfx.PlayDelayed(0.6f); }



        if (gameOverUI != null) gameOverUI.SetActive(true);

        yield return new WaitForSecondsRealtime(respawnDelay);

        if (gameOverUI != null) gameOverUI.SetActive(false);



        Destroy(sfxObj);

        foreach (AudioSource src in pausedSources)

            if (src != null) src.UnPause();



        RespawnAtCheckpoint();



        foreach (MonoBehaviour mb in disabledScripts)

            if (mb != null) mb.enabled = true;



        CarCollisionHandler.IsPlayerDead = false;

        isDyingToZombies = false;

    }



    public void RespawnAtCheckpoint()

    {

        currentHealth = maxHealth;



        if (PlayerDash.Instance != null && PlayerDash.Instance.inCarSection) return;



        if (ZombiePointGate.Instance != null)

            ZombiePointGate.Instance.OnPlayerDiedToZombies();



        Transform target = spawnPoint;

        if (target == null)

        {

            GameObject startObj = GameObject.Find("SpawnPoint Begining") ?? GameObject.Find("StartSpawn");

            if (startObj != null) target = startObj.transform;

        }



        if (target != null)

        {

            if (controller != null) controller.enabled = false;

            transform.position = target.position + Vector3.up * spawnHeightOffset;

            transform.rotation = target.rotation;

            Physics.SyncTransforms();

            if (controller != null) controller.enabled = true;

        }

    }



    void OnGUI()

    {

        if (TutorialManager.IsTutorialActive || CarCollisionHandler.IsPlayerDead || Time.timeScale == 0f || boxTex == null) return;



        float scale = Mathf.Max(1f, Screen.height / 1080f);

        float width = 460f * scale;

        float height = 56f * scale;

        float x = 28f * scale;

        float y = 28f * scale;



        GUI.color = new Color(0.05f, 0.05f, 0.08f, 0.9f);

        GUI.DrawTexture(new Rect(x - 4 * scale, y - 4 * scale, width + 8 * scale, height + 8 * scale), boxTex);



        float pct = Mathf.Clamp01(currentHealth / Mathf.Max(1f, maxHealth));

        GUI.color = pct > 0.35f ? new Color(0.15f, 0.85f, 0.3f) : new Color(0.9f, 0.15f, 0.15f);

        GUI.DrawTexture(new Rect(x, y, width * pct, height), boxTex);



        GUIStyle style = new GUIStyle(GUI.skin.label)

        {

            alignment = TextAnchor.MiddleCenter,

            fontStyle = FontStyle.Bold,

            fontSize = Mathf.RoundToInt(24f * scale)

        };



        string label = "HEALTH: " + Mathf.CeilToInt(currentHealth) + " / " + Mathf.CeilToInt(maxHealth);

        GUI.color = Color.black;

        GUI.Label(new Rect(x + 2 * scale, y + 2 * scale, width, height), label, style);

        GUI.color = Color.white;

        GUI.Label(new Rect(x, y, width, height), label, style);

    }

}