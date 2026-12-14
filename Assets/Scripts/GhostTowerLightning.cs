using UnityEngine;

using System.Collections;



[RequireComponent(typeof(LineRenderer), typeof(BoxCollider))]

public class GhostTowerLightning : MonoBehaviour

{

    [Header("Drag Ghost Tower / Boss Ghost & Ghost Spawn Here!")]

    public Transform ghostTowerTarget;

    public Transform ghostSpawnPoint;

    public float safeSpawnRadius = 20f;



    [Header("Thunder Sound")]

    public AudioClip lightningBoltSound;

    [Range(0f, 1f)] public float soundVolume = 0.25f;

    public float soundCooldown = 2.5f;



    [Header("Strike Area & Timing")]

    public float activeDistance = 250f;

    public Vector2 zoneBounds = new Vector2(30f, 30f);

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

    private Vector3 currentStrikePos;

    private bool isStriking = false;

    private bool alreadyKilled = false;

    private static float lastGhostSoundTime = -10f;



    void Awake()

    {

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

        StartCoroutine(GhostBoltLoop());

    }



    IEnumerator GhostBoltLoop()

    {

        yield return new WaitForSeconds(Random.Range(0f, delayBetweenBolts));



        while (true)

        {

            yield return new WaitForSeconds(delayBetweenBolts);



            if (playerHealth != null && playerHealth.currentHealth > 0)

                alreadyKilled = false;



            Vector3 center = (ghostTowerTarget != null) ? ghostTowerTarget.position : transform.position;

            float distToPlayer = (player != null) ? Vector3.Distance(player.position, center) : 9999f;



            if (distToPlayer > activeDistance || alreadyKilled || (playerHealth != null && playerHealth.currentHealth <= 0))

            {

                line.enabled = false;

                box.enabled = false;

                isStriking = false;

                continue;

            }



            float rx = Random.Range(-zoneBounds.x * 0.5f, zoneBounds.x * 0.5f);

            float rz = Random.Range(-zoneBounds.y * 0.5f, zoneBounds.y * 0.5f);

            Vector3 candidatePos = new Vector3(center.x + rx, player.position.y, center.z + rz);



            if (ghostSpawnPoint != null)

            {

                float distToSpawn = Vector2.Distance(

                new Vector2(candidatePos.x, candidatePos.z),

                new Vector2(ghostSpawnPoint.position.x, ghostSpawnPoint.position.z)

                );

                if (distToSpawn < safeSpawnRadius) continue;

            }



            currentStrikePos = candidatePos;

            DrawZigzag(currentStrikePos);

            box.center = transform.InverseTransformPoint(currentStrikePos + new Vector3(0f, boltHeight * 0.5f, 0f));



            line.enabled = true;

            box.enabled = true;

            isStriking = true;



            if (lightningBoltSound != null && soundVolume > 0.001f && Time.time - lastGhostSoundTime >= soundCooldown)

            {

                lastGhostSoundTime = Time.time;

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

            KillAndRespawnAtGhost();

    }



    void OnTriggerEnter(Collider other)

    {

        if (!isStriking || alreadyKilled) return;

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player") || other.name.Contains("Player"))

            KillAndRespawnAtGhost();

    }



    void KillAndRespawnAtGhost()

    {

        if (alreadyKilled) return;

        alreadyKilled = true;

        isStriking = false;

        line.enabled = false;

        box.enabled = false;



        if (playerHealth != null)

        {

            playerHealth.TakeDamage(9999);

            if (playerHealth.currentHealth > 0)

            {

                playerHealth.currentHealth = 0;

                if (playerHealth.gameOverUI != null) playerHealth.gameOverUI.SetActive(true);

            }

        }



        if (player != null && ghostSpawnPoint != null)

        {

            CharacterController cc = player.GetComponent<CharacterController>();

            if (cc != null) cc.enabled = false;

            player.position = ghostSpawnPoint.position;

            player.rotation = ghostSpawnPoint.rotation;

            if (cc != null) cc.enabled = true;

        }

    }

}