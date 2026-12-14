using System.Collections;

using UnityEngine;

using UnityEngine.Video;

using UnityEngine.UI;



public class FullIntroSequence : MonoBehaviour

{

    [Header("The 3 Intro Screens (In Order)")]

    public GameObject step1_TransitionScreen; // Drag your 1st screen (e.g. Transition Video/Panel) here

    public GameObject step2_NotebookScreen;   // Drag your 2nd screen (Notebook Screen) here

    public GameObject step3_TitleScreen;      // Drag your 3rd screen (Title Screen) here



    [Header("Step 1 Video Auto-Advance (Optional)")]

    public bool autoAdvanceTransitionVideo = true;

    public float transitionFallbackSeconds = 4f;



    private int currentStep = 0;

    private bool canClick = true;



    void Start()

    {

        // Freeze gameplay & hide top-left health bar until all 3 screens finish

        Time.timeScale = 0f;



        // Turn off all 3 first, then start Step 1

        if (step1_TransitionScreen != null) step1_TransitionScreen.SetActive(false);

        if (step2_NotebookScreen != null) step2_NotebookScreen.SetActive(false);

        if (step3_TitleScreen != null) step3_TitleScreen.SetActive(false);



        ShowStep(1);

    }



    void Update()

    {

        // Left-click or press Space/Enter to advance through the screens

        if (canClick && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))

        {

            NextStep();

        }

    }



    public void NextStep()

    {

        ShowStep(currentStep + 1);

    }



    void ShowStep(int step)

    {

        currentStep = step;



        if (step == 1)

        {

            if (step1_TransitionScreen != null)

            {

                step1_TransitionScreen.SetActive(true);

                VideoPlayer vp = step1_TransitionScreen.GetComponentInChildren<VideoPlayer>(true);

                if (vp != null)

                {

                    vp.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;

                    vp.Play();

                    if (autoAdvanceTransitionVideo)

                    {

                        StartCoroutine(WaitForTransitionVideo(vp));

                    }

                }

            }

            else

            {

                // Skip straight to Step 2 if Step 1 isn't assigned

                ShowStep(2);

            }

        }

        else if (step == 2)

        {

            if (step1_TransitionScreen != null) step1_TransitionScreen.SetActive(false);

            if (step2_NotebookScreen != null)

            {

                step2_NotebookScreen.SetActive(true);

            }

            else

            {

                ShowStep(3);

            }

        }

        else if (step == 3)

        {

            if (step2_NotebookScreen != null) step2_NotebookScreen.SetActive(false);

            if (step3_TitleScreen != null)

            {

                step3_TitleScreen.SetActive(true);

            }

            else

            {

                FinishIntro();

            }

        }

        else

        {

            FinishIntro();

        }

    }



    IEnumerator WaitForTransitionVideo(VideoPlayer vp)

    {

        canClick = false;

        float waitTime = vp.length > 0 ? (float)vp.length : transitionFallbackSeconds;

        yield return new WaitForSecondsRealtime(waitTime);

        canClick = true;



        // Only auto-advance if the user didn't already skip past Step 1

        if (currentStep == 1)

        {

            ShowStep(2);

        }

    }



    public void FinishIntro()

    {

        if (step1_TransitionScreen != null) step1_TransitionScreen.SetActive(false);

        if (step2_NotebookScreen != null) step2_NotebookScreen.SetActive(false);

        if (step3_TitleScreen != null) step3_TitleScreen.SetActive(false);



        // Unfreeze game and show health bar!

        Time.timeScale = 1f;

        gameObject.SetActive(false);

    }

}