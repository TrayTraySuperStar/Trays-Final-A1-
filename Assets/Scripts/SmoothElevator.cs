using UnityEngine;

using System.Collections;



public class SmoothElevator : MonoBehaviour

{

    public Transform player;

    public AudioClip elevatorHumClip;

    public AudioClip topDingClip;

    public float rideDurationSeconds = 4.5f; // Tweak this in the Inspector to match exact time to reach the top!

    public float hearRange = 700f;



    private AudioSource humAudio;

    private AudioSource dingAudio;

    private float lastY;

    private bool isRiding = false;



    private void Start()

    {

        lastY = transform.position.y;



        humAudio = gameObject.AddComponent<AudioSource>();

        humAudio.clip = elevatorHumClip;

        humAudio.loop = true;

        humAudio.playOnAwake = false;

        humAudio.spatialBlend = 0f;

        humAudio.priority = 0;



        dingAudio = gameObject.AddComponent<AudioSource>();

        dingAudio.clip = topDingClip;

        dingAudio.loop = false;

        dingAudio.playOnAwake = false;

        dingAudio.spatialBlend = 0f;

        dingAudio.priority = 0;

    }



    private void Update()

    {

        float currentY = transform.position.y;

        float deltaY = currentY - lastY;

        lastY = currentY;



        if (!isRiding && deltaY > 0.02f)

        {

            bool nearPlayer = player == null || Vector3.Distance(player.position, transform.position) <= hearRange;

            if (nearPlayer) StartCoroutine(RideAudioTimer());

        }

    }



    private IEnumerator RideAudioTimer()

    {

        isRiding = true;

        if (elevatorHumClip != null) humAudio.Play();



        yield return new WaitForSeconds(rideDurationSeconds);



        humAudio.Stop();

        if (topDingClip != null) dingAudio.Play();



        // Wait a few seconds before resetting so the downward trip doesn't re-trigger the top ding

        yield return new WaitForSeconds(rideDurationSeconds + 2f);

        isRiding = false;

    }

}