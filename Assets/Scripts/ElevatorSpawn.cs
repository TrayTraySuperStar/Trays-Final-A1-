using UnityEngine;



public class ElevatorSpawn : MonoBehaviour

{

    public Transform player;

    public AudioSource mainBackgroundMusic;

    public float triggerRadius = 250f;

    public Vector3 respawnOffset = new Vector3(0f, 30f, 0f);



    public static bool ghostCheckpointReached = false;

    private CharacterController cc;

    private Vector3 initialSpawnPos;

    private bool initialized = false;

    private bool wasDeadOrGameOver = false;



    private void Start()

    {

        ghostCheckpointReached = false;

        if (player == null) return;

        cc = player.GetComponent<CharacterController>();

        Invoke(nameof(CacheInitialSpawn), 0.25f);

    }



    private void CacheInitialSpawn()

    {

        if (player != null) { initialSpawnPos = player.position; initialized = true; }

    }



    private void LateUpdate()

    {

        if (!initialized || player == null) return;



        Vector2 p2D = new Vector2(player.position.x, player.position.z);

        Vector2 pad2D = new Vector2(transform.position.x, transform.position.z);



        // 1. Activate checkpoint when stepping onto RealGhostSpawnPoint

        if (!ghostCheckpointReached && Vector2.Distance(p2D, pad2D) <= triggerRadius)

        {

            ghostCheckpointReached = true;

            if (mainBackgroundMusic != null && mainBackgroundMusic.isPlaying)

                mainBackgroundMusic.Stop();

        }



        if (!ghostCheckpointReached) return;



        // 2. Check if Player just died (Convert.ToSingle safely handles float OR int health!)

        bool isDeadNow = false;

        MonoBehaviour health = player.GetComponent("PlayerHealth") as MonoBehaviour;

        if (health != null)

        {

            var hpField = health.GetType().GetField("currentHealth");

            if (hpField != null && System.Convert.ToSingle(hpField.GetValue(health)) <= 0f)

                isDeadNow = true;

        }

        if (isDeadNow) wasDeadOrGameOver = true;



        // 3. Teleport back to Elevator pad once respawned near StartSpawn

        if (wasDeadOrGameOver && !isDeadNow)

        {

            float distToInitial = Vector2.Distance(p2D, new Vector2(initialSpawnPos.x, initialSpawnPos.z));

            if (distToInitial < 250f)

            {

                wasDeadOrGameOver = false;

                if (cc != null) cc.enabled = false;

                player.position = transform.position + respawnOffset;

                if (cc != null) cc.enabled = true;



                if (mainBackgroundMusic != null && mainBackgroundMusic.isPlaying)

                    mainBackgroundMusic.Stop();

            }

        }

    }

}