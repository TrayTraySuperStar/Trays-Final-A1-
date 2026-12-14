using System.Collections;

using UnityEngine;

using UnityEngine.Video;



public class IntroTransition : MonoBehaviour

{

    public GameObject introAnimationObject;

    public GameObject notebookObject;

    public VideoPlayer introVideoPlayer;

    public AudioSource introMusic;

    public AudioSource notebookMusic;

    public AudioClip clickSound;

    public float delayBeforeClick = 25.0f;

    public float fadeDuration = 1.5f;



    private AudioSource sfxSource;

    private CanvasGroup introGroup;

    private CanvasGroup notebookGroup;

    private float timer = 0f;

    private bool hasTransitioned = false;



    void Start()

    {

        sfxSource = GetComponent<AudioSource>();

        if (sfxSource == null) sfxSource = gameObject.AddComponent<AudioSource>();

        sfxSource.playOnAwake = false;



        if (introAnimationObject != null)

        {

            introAnimationObject.SetActive(true);

            introGroup = introAnimationObject.GetComponent<CanvasGroup>();

            if (introGroup == null) introGroup = introAnimationObject.AddComponent<CanvasGroup>();

            introGroup.alpha = 1f;

        }



        if (notebookObject != null)

        {

            notebookGroup = notebookObject.GetComponent<CanvasGroup>();

            if (notebookGroup == null) notebookGroup = notebookObject.AddComponent<CanvasGroup>();

            notebookGroup.alpha = 0f;

            notebookObject.SetActive(false);

        }



        if (notebookMusic != null)

        {

            notebookMusic.Stop();

            notebookMusic.volume = 0f;

        }

    }



    void Update()

    {

        timer += Time.deltaTime;



        if (timer >= delayBeforeClick && !hasTransitioned && (Input.GetMouseButtonDown(0) || Input.anyKeyDown))

        {

            hasTransitioned = true;



            if (sfxSource != null && clickSound != null)

            {

                sfxSource.PlayOneShot(clickSound);

            }



            StartCoroutine(FadeToNotebook());

        }

    }



    IEnumerator FadeToNotebook()

    {

        if (notebookObject != null)

            notebookObject.SetActive(true);



        float startIntroVol = (introMusic != null) ? introMusic.volume : 1f;



        if (notebookMusic != null)

        {

            notebookMusic.volume = 0f;

            notebookMusic.Play();

        }



        float t = 0f;

        while (t < fadeDuration)

        {

            t += Time.deltaTime;

            float progress = Mathf.Clamp01(t / fadeDuration);



            if (introGroup != null) introGroup.alpha = 1f - progress;

            if (notebookGroup != null) notebookGroup.alpha = progress;



            if (introMusic != null) introMusic.volume = Mathf.Lerp(startIntroVol, 0f, progress);

            if (notebookMusic != null) notebookMusic.volume = Mathf.Lerp(0f, 1f, progress);



            yield return null;

        }



        foreach (AudioSource src in FindObjectsByType<AudioSource>())

        {

            if (src != notebookMusic && src.GetComponent("ButtonClickSound>") == null)

            {

                src.loop = false;

                src.Stop();

                src.enabled = false;

            }

        }



        foreach (VideoPlayer vp in FindObjectsByType<VideoPlayer>())

        {

            vp.isLooping = false;

            vp.Stop();

            vp.gameObject.SetActive(false);

        }



        if (introAnimationObject != null)

            introAnimationObject.SetActive(false);

    }

}