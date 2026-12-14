using System.Collections;

using UnityEngine;

using UnityEngine.UI;

using UnityEngine.Video;



public class NoteBookMusic : MonoBehaviour

{

    public VideoPlayer introVideo;          // Drag "Video Player" here

    public RawImage introScreen;            // Drag "Intro Animation" here

    public AudioSource introMusicToStop;    // Drag "Backround Music" or "Trays music..." here (if used)

    public AudioSource notebookMusic;       // Drag "GameObject" (Audio Source) here

    public float fadeDuration = 1.5f;



    private bool hasStarted = false;



    void Start()

    {

        if (introVideo != null)

        {

            // Triggers automatically the exact moment the intro video finishes

            introVideo.loopPointReached += OnVideoFinished;

        }

    }



    private void OnVideoFinished(VideoPlayer vp)

    {

        if (!hasStarted)

        {

            hasStarted = true;

            StartCoroutine(FadeOutAndPlayMusic());

        }

    }



    private IEnumerator FadeOutAndPlayMusic()

    {

        Color startColor = introScreen != null ? introScreen.color : Color.white;

        float startIntroVol = introMusicToStop != null ? introMusicToStop.volume : 0f;

        float startVideoVol = introVideo != null ? introVideo.GetDirectAudioVolume(0) : 0f;



        float elapsed = 0f;



        while (elapsed < fadeDuration)

        {

            elapsed += Time.deltaTime;

            float t = elapsed / fadeDuration;



            if (introScreen != null)

            {

                float alpha = Mathf.Lerp(startColor.a, 0f, t);

                introScreen.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            }



            if (introMusicToStop != null)

                introMusicToStop.volume = Mathf.Lerp(startIntroVol, 0f, t);



            if (introVideo != null)

                introVideo.SetDirectAudioVolume(0, Mathf.Lerp(startVideoVol, 0f, t));



            yield return null;

        }



        if (introScreen != null)

            introScreen.gameObject.SetActive(false);



        if (introMusicToStop != null)

            introMusicToStop.Stop();



        if (introVideo != null)

            introVideo.Stop();



        if (notebookMusic != null && !notebookMusic.isPlaying)

            notebookMusic.Play();

    }

}