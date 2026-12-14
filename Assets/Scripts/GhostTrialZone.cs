using UnityEngine;



public class GhostTrialZone : MonoBehaviour

{

    public AudioClip ghostAudioClip;

    private AudioSource zoneAudio;



    void Start()

    {

        zoneAudio = gameObject.AddComponent<AudioSource>();

        zoneAudio.clip = ghostAudioClip;

        zoneAudio.loop = true;

        zoneAudio.playOnAwake = false;

    }



    void OnTriggerEnter(Collider other)

    {

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))

        {

            if (ghostAudioClip != null && !zoneAudio.isPlaying) zoneAudio.Play();

        }

    }



    void OnTriggerExit(Collider other)

    {

        if (other.CompareTag("Player") || other.transform.root.CompareTag("Player"))

        {

            if (zoneAudio.isPlaying) zoneAudio.Stop();

        }

    }

}