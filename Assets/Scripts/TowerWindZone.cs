using System.Collections;

using System.Collections.Generic;

using UnityEngine;



public class TowerWindZone : MonoBehaviour

{

    public static bool IsTowerGameOver = false;

    public static Vector3 CurrentWindVelocity = Vector3.zero;



    [Header("Magical Green Wind Settings")]

    public Vector3 windDirection = new Vector3(-1f, 0f, 0f);

    public float windStrength = 150f;

    public AudioClip windLoopClip;

    [Range(0f, 2f)] public float windVolume = 1.6f;



    [Header("Fall Death & Respawn")]

    public float fallDistanceToDie = 400f;

    public Transform towerSpawnPoint;

    public GameObject gameOverUI;

    public AudioClip deathSoundClip;

    public AudioClip gameOverSoundClip;

    public float respawnDelay = 2.5f;



    private AudioSource windSourceA;

    private AudioSource windSourceB;

    private AudioSource sfxSource;

    private CharacterController playerCC;

    private Rigidbody playerRb;

    private Transform playerTransform;

    private BoxCollider boxCol;

    private bool isDead = false;

    private bool wasOnTower = false;

    private float cooldownAfterRespawn = 0f;

    private List<GameObject> autoFoundHud = new List<GameObject>();

    private List<AudioSource> pausedMusicSources = new List<AudioSource>();



    void Start()

    {

        IsTowerGameOver = false;

        CurrentWindVelocity = Vector3.zero;

        boxCol = GetComponent<BoxCollider>();



        windSourceA = gameObject.AddComponent<AudioSource>();

        windSourceA.playOnAwake = false;

        windSourceA.loop = true;

        windSourceA.spatialBlend = 0f;

        windSourceA.clip = windLoopClip;



        windSourceB = gameObject.AddComponent<AudioSource>();

        windSourceB.playOnAwake = false;

        windSourceB.loop = true;

        windSourceB.spatialBlend = 0f;

        windSourceB.clip = windLoopClip;



        sfxSource = gameObject.AddComponent<AudioSource>();

        sfxSource.playOnAwake = false;

        sfxSource.spatialBlend = 0f;

        sfxSource.volume = 1f;



        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)

        {

            PlayerAttack pa = FindAnyObjectByType<PlayerAttack>();

            if (pa != null) player = pa.gameObject;

        }



        if (player != null)

        {

            playerTransform = player.transform;

            playerCC = player.GetComponent<CharacterController>();

            playerRb = player.GetComponent<Rigidbody>();

        }



        Canvas canvas = FindAnyObjectByType<Canvas>();

        if (canvas != null)

        {

            foreach (Transform child in canvas.transform)

            {

                string n = child.name.ToLower();

                if (n.Contains("health") || n.Contains("hp") || n.Contains("bar") || n.Contains("hud") || n.Contains("point"))

                {

                    if (gameOverUI == null || child.gameObject != gameOverUI)

                        autoFoundHud.Add(child.gameObject);

                }

            }

        }



        CreateSleekGreenWind();

    }



    void CreateSleekGreenWind()

    {

        GameObject fxObj = new GameObject("MagicalGreenWindFX");

        fxObj.transform.SetParent(transform);

        fxObj.transform.position = boxCol != null ? boxCol.bounds.center : transform.position;

        fxObj.transform.rotation = Quaternion.LookRotation(windDirection.normalized);



        ParticleSystem ps = fxObj.AddComponent<ParticleSystem>();

        var main = ps.main;

        main.startColor = new Color(0.15f, 1f, 0.45f, 0.75f);

        main.startSize = new ParticleSystem.MinMaxCurve(1.2f, 2.8f);

        main.startSpeed = new ParticleSystem.MinMaxCurve(220f, 380f);

        main.startLifetime = 3.2f;

        main.maxParticles = 600;



        var emission = ps.emission;

        emission.rateOverTime = 140f;



        var shape = ps.shape;

        shape.shapeType = ParticleSystemShapeType.Box;

        Vector3 boundsSize = boxCol != null ? boxCol.bounds.size : new Vector3(1200f, 120f, 1200f);

        shape.scale = new Vector3(boundsSize.z * 0.7f, boundsSize.y * 0.6f, boundsSize.x * 0.7f);



        var trails = ps.trails;

        trails.enabled = true;

        trails.lifetime = 0.22f;

        trails.widthOverTrail = 0.22f;



        var renderer = fxObj.GetComponent<ParticleSystemRenderer>();

        Shader s = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit");

        Material mat = new Material(s);

        mat.SetColor("_BaseColor", new Color(0.2f, 1f, 0.5f, 0.85f));

        mat.SetColor("_Color", new Color(0.2f, 1f, 0.5f, 0.85f));

        renderer.material = mat;

        renderer.trailMaterial = mat;

    }



    void Update()

    {

        if (playerTransform == null)

        {

            CurrentWindVelocity = Vector3.zero;

            return;

        }



        bool externalGameOver = (gameOverUI != null && gameOverUI.activeInHierarchy && !isDead);

        IsTowerGameOver = isDead || externalGameOver;



        if (cooldownAfterRespawn > 0f)

        {

            cooldownAfterRespawn -= Time.deltaTime;

            CurrentWindVelocity = Vector3.zero;

            return;

        }



        if (IsTowerGameOver)

        {

            wasOnTower = false;

            CurrentWindVelocity = Vector3.zero;

            StopWindAudio();

            return;

        }



        bool insideWindBox = (boxCol != null && boxCol.bounds.Contains(playerTransform.position));



        if (insideWindBox)

        {

            wasOnTower = true;

            PlayLoudWindAudio();



            float gust = 0.8f + Mathf.PerlinNoise(Time.time * 1.5f, 0f) * 0.6f;

            CurrentWindVelocity = windDirection.normalized * (windStrength * gust);



            if (playerCC == null && playerRb != null && !playerRb.isKinematic)

            {

                playerRb.AddForce(CurrentWindVelocity, ForceMode.Acceleration);

            }

        }

        else

        {

            CurrentWindVelocity = Vector3.zero;

            StopWindAudio();

        }



        float towerBottomY = boxCol != null ? boxCol.bounds.min.y : transform.position.y;

        if (wasOnTower && playerTransform.position.y <= towerBottomY - fallDistanceToDie)

        {

            StartCoroutine(HandleTowerFallDeath());

        }

    }



    void OnDisable()

    {

        CurrentWindVelocity = Vector3.zero;

    }



    void PlayLoudWindAudio()

    {

        if (windLoopClip == null) return;

        windSourceA.volume = Mathf.Clamp01(windVolume);

        windSourceB.volume = Mathf.Clamp01(windVolume - 0.6f);



        if (!windSourceA.isPlaying) windSourceA.Play();

        if (windVolume > 1f && !windSourceB.isPlaying) windSourceB.Play();

    }



    void StopWindAudio()

    {

        if (windSourceA.isPlaying) windSourceA.Stop();

        if (windSourceB.isPlaying) windSourceB.Stop();

    }



    IEnumerator HandleTowerFallDeath()

    {

        isDead = true;

        IsTowerGameOver = true;

        wasOnTower = false;

        CurrentWindVelocity = Vector3.zero;

        StopWindAudio();



        pausedMusicSources.Clear();



        foreach (AudioSource src in FindObjectsByType<AudioSource>())

        {

            if (src != null && src != sfxSource && src != windSourceA && src != windSourceB && src.isPlaying)

            {

                src.Pause();

                pausedMusicSources.Add(src);

            }

        }



        CarCollisionHandler.IsPlayerDead = true;

        foreach (GameObject hud in autoFoundHud)

            if (hud != null) hud.SetActive(false);



        if (deathSoundClip != null) sfxSource.PlayOneShot(deathSoundClip, 1f);

        if (gameOverSoundClip != null) sfxSource.PlayOneShot(gameOverSoundClip, 1f);

        if (gameOverUI != null) gameOverUI.SetActive(true);



        yield return new WaitForSeconds(respawnDelay);



        if (gameOverUI != null) gameOverUI.SetActive(false);



        foreach (AudioSource src in pausedMusicSources)

        {

            if (src != null) src.UnPause();

        }

        pausedMusicSources.Clear();



        CarCollisionHandler.IsPlayerDead = false;

        foreach (GameObject hud in autoFoundHud)

            if (hud != null) hud.SetActive(true);



        if (towerSpawnPoint != null)

        {

            if (playerCC != null) playerCC.enabled = false;

            playerTransform.position = towerSpawnPoint.position + Vector3.up * 4f;

            if (playerRb != null && !playerRb.isKinematic) playerRb.linearVelocity = Vector3.zero;

            if (playerCC != null) playerCC.enabled = true;

        }



        cooldownAfterRespawn = 1.0f;

        isDead = false;

        IsTowerGameOver = false;

    }

}