using UnityEngine;

using System.Collections;



[RequireComponent(typeof(LineRenderer), typeof(BoxCollider))]

public class OtherSideLightning : MonoBehaviour

{

    [Header("Road Center & Offset")]

    [Tooltip("How far across the road to mirror the bolts (try 30, or -30 if it goes the wrong way)")]

    public float acrossRoadOffset = 35f;



    [Header("Section Spawn Point")]

    public Transform sectionSpawnPoint;

    public float safeSpawnRadius = 20f;



    [Header("Activation & Strike Bounds")]

    public float activeDistance = 300f;

    public Vector2 zoneBounds = new Vector2(15f, 15f);



    [Header("Bolt Size & Timing")]

    public float boltHeight = 600f;

    public float boltWidth = 4.5f;

    public float zigzagAmount = 22f;

    public float flashDuration = 0.28f;

    public float delayBetweenBolts = 0.65f;



    private LineRenderer line;

    private BoxCollider box;

    private Transform player;

    private PlayerHealth playerHealth;

    private Vector3 mirroredCenter;

    private Vector3 currentStrikePos;

    private bool isStriking = false;

    private bool alreadyKilled = false;



    void Awake()

    {

        mirroredCenter = transform.position + new Vector3(acrossRoadOffset, 0f, 0f);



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

        StartCoroutine(MirroredBoltLoop());

    }



    IEnumerator MirroredBoltLoop()

    {

        yield return new WaitForSeconds(Random.Range(0f, delayBetweenBolts));



        while (true)

        {

            yield return new WaitForSeconds(delayBetweenBolts);



            if (playerHealth != null && playerHealth.currentHealth > 0)

                alreadyKilled = false;



            float distToPlayer = (player != null) ? Vector3.Distance(player.position, mirroredCenter) : 9999f;

            if (distToPlayer > activeDistance || alreadyKilled || (playerHealth != null && playerHealth.currentHealth <= 0))

            {

                line.enabled = false;

                box.enabled = false;

                isStriking = false;

                continue;

            }



            float rx = Random.Range(-zoneBounds.x * 0.5f, zoneBounds.x * 0.5f);

            float rz = Random.Range(-zoneBounds.y * 0.5f, zoneBounds.y * 0.5f);

            Vector3 candidatePos = new Vector3(mirroredCenter.x + rx, player.position.y, mirroredCenter.z + rz);



            if (sectionSpawnPoint != null)

            {

                float distToSpawn = Vector2.Distance(

                new Vector2(candidatePos.x, candidatePos.z),

                new Vector2(sectionSpawnPoint.position.x, sectionSpawnPoint.position.z)

                );

                if (distToSpawn < safeSpawnRadius) continue;

            }



            currentStrikePos = candidatePos;

            DrawZigzag(currentStrikePos);

            box.center = transform.InverseTransformPoint(currentStrikePos + new Vector3(0f, boltHeight * 0.5f, 0f));



            line.enabled = true;

            box.enabled = true;

            isStriking = true;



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

            KillPlayer();

    }



    void OnTriggerEnter(Collider other)

    {

        if (!isStriking || alreadyKilled) return;

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player") || other.name.Contains("Player"))

            KillPlayer();

    }



    void KillPlayer()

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

    }

}