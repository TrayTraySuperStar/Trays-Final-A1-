using UnityEngine;



public class GhostProximitySound : MonoBehaviour

{

    public Transform player;

    public AudioClip ghostSoundClip;

    public float hearDistance = 550f;

    public float maxFloorHeightDiff = 180f; // Prevents lower-floor ghosts from bleeding up to the Boss floor!

    [Range(0f, 1f)] public float maxVolume = 1.0f;



    private AudioSource dedicatedAudio;



    private void Start()

    {

        if (player == null)

        {

            GameObject pObj = GameObject.Find("Player");

            if (pObj != null) player = pObj.transform;

        }



        // Always create a dedicated AudioSource so GhostPatrol doesn't overwrite or stop it

        dedicatedAudio = gameObject.AddComponent<AudioSource>();

        dedicatedAudio.clip = ghostSoundClip;

        dedicatedAudio.loop = true;

        dedicatedAudio.playOnAwake = false;

        dedicatedAudio.spatialBlend = 0f;

        dedicatedAudio.priority = 0; // Highest priority so Unity never mutes the Boss Ghost laugh

        dedicatedAudio.volume = 0f;

    }



    private void Update()

    {

        if (player == null || ghostSoundClip == null || dedicatedAudio == null) return;



        float heightDiff = Mathf.Abs(player.position.y - transform.position.y);

        float horizontalDist = Vector2.Distance(

        new Vector2(player.position.x, player.position.z),

        new Vector2(transform.position.x, transform.position.z)

        );



        // Only play when Player is on the SAME floor and within horizontal range

        if (heightDiff <= maxFloorHeightDiff && horizontalDist <= hearDistance)

        {

            if (!dedicatedAudio.isPlaying)

                dedicatedAudio.Play();



            float closeness = 1f - (horizontalDist / hearDistance);

            dedicatedAudio.volume = Mathf.Clamp01(closeness) * maxVolume;

        }

        else if (dedicatedAudio.isPlaying)

        {

            dedicatedAudio.Stop();

        }

    }

}