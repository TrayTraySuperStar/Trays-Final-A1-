using System.Collections;

using System.Collections.Generic;

using System.Reflection;

using UnityEngine;



public class CarCollisionHandler : MonoBehaviour

{

    public static bool IsPlayerDead = false;



    public float hitRadius = 35f;

    public Transform spawnPoint;

    public float spawnHeightOffset = 5f;

    public GameObject gameOverUI;

    public AudioClip deathSound;

    public AudioClip gameOverSound;

    public float gameOverSoundDelay = 0.8f;

    public float soundVolume = 1f;

    public float respawnDelay = 4f;



    private static bool isRespawning = false;

    private static float lockTimer = 0f;

    private static Vector3 lockedSpawnPos;

    private static Quaternion lockedSpawnRot;

    private Transform player;



    void Awake()

    {

        IsPlayerDead = false;

        isRespawning = false;

        lockTimer = 0f;

    }



    void Start()

    {

        CharacterController cc = FindFirstObjectByType<CharacterController>();

        if (cc != null) player = cc.transform;

    }



    void Update()

    {

        if (isRespawning || Time.timeScale == 0f) return;

        if (player == null)

        {

            CharacterController cc = FindFirstObjectByType<CharacterController>();

            if (cc != null) player = cc.transform;

            if (player == null) return;

        }



        // Check HORIZONTAL (X/Z) footprint of the truck/car so tall trucks ALWAYS hit even if you walk under their chassis!

        bool hit = false;

        foreach (Renderer r in GetComponentsInChildren<Renderer>())

        {

            if (r == null) continue;

            Bounds b = r.bounds;

            float pad = hitRadius * 0.45f;

            bool inX = player.position.x >= b.min.x - pad && player.position.x <= b.max.x + pad;

            bool inZ = player.position.z >= b.min.z - pad && player.position.z <= b.max.z + pad;

            bool inY = Mathf.Abs(player.position.y - b.center.y) <= b.extents.y + 35f;

            if (inX && inZ && inY) { hit = true; break; }

        }



        if (!hit)

        {

            Vector2 pXZ = new Vector2(player.position.x, player.position.z);

            Vector2 cXZ = new Vector2(transform.position.x, transform.position.z);

            if (Vector2.Distance(pXZ, cXZ) <= hitRadius && Mathf.Abs(player.position.y - transform.position.y) <= 40f)

                hit = true;

        }



        if (hit)

            StartCoroutine(HandleCarHit());

    }



    void FixedUpdate() => EnforceSpawnLock();

    void LateUpdate() => EnforceSpawnLock();



    void EnforceSpawnLock()

    {

        if (lockTimer > 0f && player != null)

        {

            lockTimer -= Time.unscaledDeltaTime;

            CharacterController cc = player.GetComponent<CharacterController>();

            if (cc != null) cc.enabled = false;

            player.position = lockedSpawnPos;

            player.rotation = lockedSpawnRot;

            Physics.SyncTransforms();

            if (cc != null) cc.enabled = true;

        }

    }



    IEnumerator HandleCarHit()

    {

        if (isRespawning) yield break;

        isRespawning = true;

        IsPlayerDead = true;



        // 1. Freeze ALL player movement, camera, and sword scripts during Game Over!

        List<MonoBehaviour> disabledScripts = new List<MonoBehaviour>();

        foreach (MonoBehaviour mb in player.GetComponentsInChildren<MonoBehaviour>())

        {

            if (mb != null && mb.enabled && !(mb is PlayerHealth) && !(mb is ZombiePointGate) && !(mb is PlayerDash))

            {

                mb.enabled = false;

                disabledScripts.Add(mb);

            }

        }



        // 2. Pause all playing AudioSources (footsteps, music, car hums)

        List<AudioSource> pausedSources = new List<AudioSource>();

        foreach (AudioSource src in FindObjectsByType<AudioSource>())

        {

            if (src != null && src.isPlaying) { src.Pause(); pausedSources.Add(src); }

        }



        GameObject sfxObj = new GameObject("GameOverAudioPlayer");

        AudioSource sfx = sfxObj.AddComponent<AudioSource>();

        sfx.spatialBlend = 0f;

        sfx.volume = soundVolume;



        if (deathSound != null) sfx.PlayOneShot(deathSound, soundVolume);

        if (gameOverUI != null) gameOverUI.SetActive(true);



        if (gameOverSound != null)

        {

            yield return new WaitForSecondsRealtime(gameOverSoundDelay);

            sfx.clip = gameOverSound;

            sfx.Play();

            yield return new WaitForSecondsRealtime(Mathf.Max(0.1f, respawnDelay - gameOverSoundDelay));

        }

        else

        {

            yield return new WaitForSecondsRealtime(respawnDelay);

        }



        if (gameOverUI != null) gameOverUI.SetActive(false);

        Destroy(sfxObj);



        foreach (AudioSource src in pausedSources)

            if (src != null) src.UnPause();



        Transform targetSpawn = spawnPoint;

        if (targetSpawn == null)

        {

            GameObject spObj = GameObject.Find("SpawnPoint Car Section");

            if (spObj != null) targetSpawn = spObj.transform;

        }



        if (targetSpawn != null && player != null)

        {

            Vector3 centerPos = targetSpawn.position;

            Renderer padRenderer = targetSpawn.GetComponentInChildren<Renderer>();

            if (padRenderer != null) centerPos = padRenderer.bounds.center;



            lockedSpawnPos = centerPos + Vector3.up * spawnHeightOffset;

            lockedSpawnRot = targetSpawn.rotation;

            lockTimer = 0.5f;



            GameObject start1 = GameObject.Find("StartSpawn");

            if (start1 != null) { start1.transform.position = centerPos; start1.transform.rotation = targetSpawn.rotation; }

            GameObject start2 = GameObject.Find("SpawnPoint Begining");

            if (start2 != null) { start2.transform.position = centerPos; start2.transform.rotation = targetSpawn.rotation; }



            foreach (MonoBehaviour mb in player.GetComponents<MonoBehaviour>())

            {

                if (mb == null) continue;

                foreach (var f in mb.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))

                {

                    string n = f.Name.ToLower();

                    if (f.FieldType == typeof(Vector3) && (n.Contains("spawn") || n.Contains("checkpoint")))

                        f.SetValue(mb, lockedSpawnPos);

                    else if (f.FieldType == typeof(Transform) && (n.Contains("spawn") || n.Contains("checkpoint")))

                        f.SetValue(mb, targetSpawn);

                }

            }

        }



        yield return new WaitForSecondsRealtime(0.55f);



        // Re-enable movement & sword scripts

        foreach (MonoBehaviour mb in disabledScripts)

            if (mb != null) mb.enabled = true;



        IsPlayerDead = false;

        isRespawning = false;

    }

}