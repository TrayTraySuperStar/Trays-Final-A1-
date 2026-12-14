using UnityEngine;



public class ZoneAudioTrigger : MonoBehaviour

{

    public AudioClip zoneMusic;

    [Range(0f, 1f)] public float volume = 0.7f;

    public AudioSource mainBackgroundMusic; // Optional: drag "Audio Source (main the..." here to pause it while in this zone



    private AudioSource zoneSource;



    void Start()

    {

        zoneSource = gameObject.AddComponent<AudioSource>();

        zoneSource.clip = zoneMusic;

        zoneSource.loop = true;

        zoneSource.playOnAwake = false;

        zoneSource.spatialBlend = 0f;

        zoneSource.volume = volume;

    }



    void OnTriggerEnter(Collider other)

    {

        if (other.GetComponent<CharacterController>() != null || other.CompareTag("Player"))

        {

            if (mainBackgroundMusic != null && mainBackgroundMusic.isPlaying) mainBackgroundMusic.Pause();

            if (zoneMusic != null && !zoneSource.isPlaying) zoneSource.Play();

        }

    }



    void OnTriggerExit(Collider other)

    {

        if (other.GetComponent<CharacterController>() != null || other.CompareTag("Player"))

        {

            if (zoneSource.isPlaying) zoneSource.Stop();

            if (mainBackgroundMusic != null) mainBackgroundMusic.UnPause();

        }

    }

}