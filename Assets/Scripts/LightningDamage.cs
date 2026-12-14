using UnityEngine;

using System.Collections;

using System.Collections.Generic;



[RequireComponent(typeof(LineRenderer), typeof(BoxCollider))]

public class LightningDamage : MonoBehaviour

{

    [Header("Section Spawn Point (Drag Spawn Object Here!)")]

    public Transform sectionSpawnPoint;

    [Tooltip("How far away from the spawn point lightning must stay")]

    public float safeSpawnRadius = 45f;



    [Header("Thunder Sound & Volume")]

    public AudioClip lightningBoltSound;

    [Range(0f, 1f)] public float soundVolume = 0.25f;

    public float soundCooldown = 2.5f;



    [Header("Activation & Strike Bounds")]

    [Tooltip("How close the player must be for this lightning to turn on")]

    public float activeDistance = 300f;

    [Tooltip("How wide the lightning strikes around this object")]

    public Vector2 zoneBounds = new Vector2(15f, 15f);

    public float minSpreadDistance = 1f;



    [Header("Bolt Size & Timing")]

    public float boltHeight = 600f;

    public float boltWidth = 4.5f;

    public float zigzagAmount = 4.5f;

    public float flashDuration = 0.28f;

    public float delayBetweenBolts = 0.65f;



    private LineRenderer line;

    private BoxCollider box;

    private AudioSource audioSrc;

    private Transform player;

    private PlayerHealth playerHealth;

    private Vector3 zoneCenter;

    private Vector3 currentStrikePos;

    private Vector3 lastStrikePos = new Vector3(9999f, 9999f, 9999f);

    private bool isStriking = false;

    private bool alreadyKilled = false;

    private static float lastGlobalSoundTime = -10f;

    private List<AudioSource> pausedMusicSources = new List<AudioSource>();



    void Awake()

    {

        transform.localScale = Vector3.one;

        transform.rotation = Quaternion.identity;

        zoneCenter = transform.position;



        ParticleSystem ps = GetComponent<ParticleSystem>();

        if (ps != null) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystemRenderer psr = GetComponent<ParticleSystemRenderer>();

        if (psr != null) psr.enabled = false;



        line = GetComponent<LineRenderer>();

        line.loop = false;

        line.useWorldSpace = true;

        line.positionCount = 7;

        line.startWidth = boltWidth;

        line.endWidth = boltWidth * 0.5f;



        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");

        if (unlit == null) unlit = Shader.Find("Sprites/Default");

        Material mat = new Material(unlit);

        mat.color = new Color(1f, 0.92f, 0.15f, 1f);

        line.material = mat;

        line.startColor = new Color(1f, 0.92f, 0.15f, 1f);

        line.endColor = Color.white;

        line.enabled = false;



        box = GetComponent<BoxCollider>();

        box.isTrigger = true;

        box.size = new Vector3((zigzagAmount + boltWidth) * 2f, boltHeight, (zigzagAmount + boltWidth) * 2f);

        box.enabled = false;



        foreach (AudioSource existing in GetComponents<AudioSource>())

        {

            existing.Stop();

            existing.playOnAwake = false;

            existing.volume = 0f;

        }



        audioSrc = gameObject.AddComponent<AudioSource>();

        audioSrc.loop = false;

        audioSrc.playOnAwake = false;

        audioSrc.spatialBlend = 0f;

    }



    void Start()

    {

        GameObject p = GameObject.FindGameObjectWithTag("Player");

        if (p == null) p = GameObject.Find("Player");

        if (p != null)

        {

            player = p.transform;

            playerHealth = p.GetComponentInChildren<PlayerHealth>();

        }

        StartCoroutine(ZoneBoltLoop());

    }



    IEnumerator ZoneBoltLoop()

    {

        yield return new WaitForSeconds(Random.Range(0f, delayBetweenBolts));



        while (true)

        {

            yield return new WaitForSeconds(delayBetweenBolts);



            if (playerHealth != null && playerHealth.currentHealth > 0)

                alreadyKilled = false;



            float distToPlayer = (player != null) ? Vector3.Distance(player.position, zoneCenter) : 9999f;

            bool playerInRange = distToPlayer <= activeDistance;



            if (!playerInRange || alreadyKilled || (playerHealth != null && playerHealth.currentHealth <= 0))

            {

                line.enabled = false;

                box.enabled = false;

                isStriking = false;

                if (audioSrc.isPlaying) audioSrc.Stop();

                continue;

            }



            float floorY = player.position.y;

            Vector3 candidatePos = zoneCenter;

            bool foundValidSpot = false;



            for (int i = 0; i < 15; i++)

            {

                float rx = Random.Range(-zoneBounds.x * 0.5f, zoneBounds.x * 0.5f);

                float rz = Random.Range(-zoneBounds.y * 0.5f, zoneBounds.y * 0.5f);

                candidatePos = new Vector3(zoneCenter.x + rx, floorY, zoneCenter.z + rz);



                bool farFromSpawn = true;

                if (sectionSpawnPoint != null)

                {

                    float distToSpawn = Vector2.Distance(

                    new Vector2(candidatePos.x, candidatePos.z),

                    new Vector2(sectionSpawnPoint.position.x, sectionSpawnPoint.position.z)

                    );

                    if (distToSpawn < safeSpawnRadius) farFromSpawn = false;

                }



                float distToLastBolt = Vector2.Distance(

                new Vector2(candidatePos.x, candidatePos.z),

                new Vector2(lastStrikePos.x, lastStrikePos.z)

                );



                if (farFromSpawn && distToLastBolt >= minSpreadDistance)

                {

                    foundValidSpot = true;

                    break;

                }

            }



            if (!foundValidSpot) continue;



            // Cancel the bolt if the ground underneath is grass

            if (Physics.Raycast(candidatePos + Vector3.up * 50f, Vector3.down, out RaycastHit hit, 100f))

            {

                string groundName = hit.collider.gameObject.name.ToLower();

                Renderer rend = hit.collider.GetComponent<Renderer>();

                string matName = (rend != null && rend.sharedMaterial != null) ? rend.sharedMaterial.name.ToLower() : "";

                if (groundName.Contains("grass") || groundName.Contains("terrain") || matName.Contains("grass") || matName.Contains("green"))

                    continue;

            }



            currentStrikePos = candidatePos;

            lastStrikePos = currentStrikePos;



            DrawZigzag(currentStrikePos);

            box.center = transform.InverseTransformPoint(currentStrikePos + new Vector3(0f, boltHeight * 0.5f, 0f));



            line.enabled = true;

            box.enabled = true;

            isStriking = true;



            if (lightningBoltSound != null && soundVolume > 0.001f && Time.time - lastGlobalSoundTime >= soundCooldown)

            {

                lastGlobalSoundTime = Time.time;

                audioSrc.PlayOneShot(lightningBoltSound, soundVolume);

            }



            yield return new WaitForSeconds(flashDuration);



            line.enabled = false;

            box.enabled = false;

            isStriking = false;

        }

    }



    void DrawZigzag(Vector3 groundPos)

    {

        line.SetPosition(0, groundPos + new Vector3(0f, boltHeight, 0f));

        line.SetPosition(1, groundPos + new Vector3(-zigzagAmount, boltHeight * 0.82f, 0f));

        line.SetPosition(2, groundPos + new Vector3(zigzagAmount, boltHeight * 0.65f, 0f));

        line.SetPosition(3, groundPos + new Vector3(-zigzagAmount, boltHeight * 0.48f, 0f));

        line.SetPosition(4, groundPos + new Vector3(zigzagAmount, boltHeight * 0.30f, 0f));

        line.SetPosition(5, groundPos + new Vector3(-zigzagAmount * 0.6f, boltHeight * 0.14f, 0f));

        line.SetPosition(6, groundPos);

    }



    void Update()

    {

        if (!isStriking || alreadyKilled || player == null) return;



        Collider playerCol = player.GetComponentInChildren<Collider>();

        Vector3 pPos = (playerCol != null) ? playerCol.bounds.center : player.position;



        float distXZ = Vector2.Distance(

        new Vector2(currentStrikePos.x, currentStrikePos.z),

        new Vector2(pPos.x, pPos.z)

        );



        if (distXZ <= zigzagAmount + boltWidth && Mathf.Abs(pPos.y - currentStrikePos.y) <= boltHeight)

            KillAndRespawnAtSection();

    }



    void OnTriggerEnter(Collider other)

    {

        if (!isStriking || alreadyKilled) return;

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player") || other.name.Contains("Player"))

            KillAndRespawnAtSection();

    }



    void OnTriggerStay(Collider other)

    {

        if (!isStriking || alreadyKilled) return;

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player") || other.name.Contains("Player"))

            KillAndRespawnAtSection();

    }



    void KillAndRespawnAtSection()

    {

        if (alreadyKilled) return;

        alreadyKilled = true;

        isStriking = false;

        line.enabled = false;

        box.enabled = false;

        if (audioSrc.isPlaying) audioSrc.Stop();



        pausedMusicSources.Clear();

        foreach (AudioSource src in Resources.FindObjectsOfTypeAll<AudioSource>())

        {

            if (!src.gameObject.scene.IsValid()) continue;



            string n = src.gameObject.name.ToLower();

            string clipName = (src.clip != null) ? src.clip.name.ToLower() : "";

            bool isDeathOrGameOverAudio = n.Contains("game over") || n.Contains("gameover") || n.Contains("death") ||

            clipName.Contains("game over") || clipName.Contains("gameover") || clipName.Contains("death");



            if (src != audioSrc && !isDeathOrGameOverAudio)

            {

                if (src.isPlaying) src.Pause();

                src.mute = true;

                pausedMusicSources.Add(src);

            }

        }



        if (playerHealth != null)

        {

            playerHealth.TakeDamage(9999);

            if (playerHealth.currentHealth > 0)

            {

                playerHealth.currentHealth = 0;

                if (playerHealth.gameOverUI != null) playerHealth.gameOverUI.SetActive(true);

            }

        }



        if (player != null)

        {

            Transform goObj = player.Find("Game over sound + anima");

            if (goObj != null)

            {

                goObj.gameObject.SetActive(true);

                Animator anim = goObj.GetComponent<Animator>();

                if (anim != null) anim.Play(0, -1, 0f);

                AudioSource goAudio = goObj.GetComponent<AudioSource>();

                if (goAudio != null) { goAudio.mute = false; goAudio.Play(); }

            }

        }



        StartCoroutine(EnforceSectionSpawnAndRestoreAudio());

    }



    IEnumerator EnforceSectionSpawnAndRestoreAudio()

    {

        float timer = 0f;

        while (timer < 3.5f)

        {

            if (player != null && sectionSpawnPoint != null)

            {

                CharacterController cc = player.GetComponent<CharacterController>();

                if (cc != null) cc.enabled = false;

                player.position = sectionSpawnPoint.position;

                player.rotation = sectionSpawnPoint.rotation;

                if (cc != null) cc.enabled = true;

            }

            yield return new WaitForSecondsRealtime(0.05f);

            timer += 0.05f;

        }



        foreach (AudioSource src in pausedMusicSources)

        {

            if (src != null)

            {

                src.mute = false;

                src.UnPause();

            }

        }

        pausedMusicSources.Clear();

    }

}