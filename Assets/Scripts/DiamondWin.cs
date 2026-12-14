using System.Collections;

using UnityEngine;

using UnityEngine.SceneManagement;

using UnityEngine.Video;

using UnityEngine.UI;

using TMPro;



public class DiamondWin : MonoBehaviour

{

    [Header("Floating & Spinning")]

    public float spinSpeed = 60f;

    public float bobHeight = 0.25f;

    public float bobSpeed = 2f;



    [Header("Collect Sound")]

    public AudioClip collectSound;

    [UnityEngine.Range(0f, 1f)] public float soundVolume = 1f;



    [Header("Win Screen & Replay")]

    public GameObject winScreenUI;

    public GameObject playAgainButton;

    public string introSceneName = "Main Menu";

    public float fallbackWaitTime = 6f;

    public float touchRadius = 200f;



    private Vector3 startPos;

    private bool hasWon = false;

    private bool showingPlayAgain = false;

    private Transform playerTransform;

    private AudioSource brickAudio;



    void Start()

    {

        startPos = transform.position;



        brickAudio = GetComponent<AudioSource>();

        if (brickAudio == null)

        {

            brickAudio = gameObject.AddComponent<AudioSource>();

        }

        brickAudio.playOnAwake = false;

        brickAudio.spatialBlend = 0f;



        CharacterController cc = FindFirstObjectByType<CharacterController>();

        if (cc != null) playerTransform = cc.transform;



        if (playAgainButton != null)

        {

            playAgainButton.SetActive(false);

            Button btn = playAgainButton.GetComponent<Button>();

            if (btn != null)

            {

                btn.onClick.RemoveAllListeners();

                btn.onClick.AddListener(RestartGame);

            }

        }

    }



    void Update()

    {

        if (!hasWon)

        {

            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);

            float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;

            transform.position = new Vector3(transform.position.x, newY, transform.position.z);



            if (playerTransform != null && Vector3.Distance(transform.position, playerTransform.position) <= touchRadius)

            {

                TriggerWin();

            }

        }



        if (showingPlayAgain)

        {

            if (playAgainButton != null)

            {

                float alpha = Mathf.PingPong(Time.unscaledTime * 2f, 1f);

                TextMeshProUGUI tmp = playAgainButton.GetComponentInChildren<TextMeshProUGUI>();

                if (tmp != null)

                {

                    Color c = tmp.color;

                    tmp.color = new Color(c.r, c.g, c.b, alpha);

                }

                Text legacyText = playAgainButton.GetComponentInChildren<Text>();

                if (legacyText != null)

                {

                    Color c = legacyText.color;

                    legacyText.color = new Color(c.r, c.g, c.b, alpha);

                }

            }



            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))

            {

                RestartGame();

            }

        }

    }



    private void OnTriggerEnter(Collider other)

    {

        if (other.GetComponent<CharacterController>() != null || other.CompareTag("Player"))

        {

            TriggerWin();

        }

    }



    void TriggerWin()

    {

        if (hasWon) return;

        hasWon = true;

        Time.timeScale = 0f;



        Cursor.lockState = CursorLockMode.None;

        Cursor.visible = true;



        AudioSource[] allAudio = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);

        foreach (AudioSource audio in allAudio)

        {

            if (winScreenUI != null && audio.transform.IsChildOf(winScreenUI.transform)) continue;

            audio.Stop();

        }



        if (collectSound != null && brickAudio != null)

        {

            brickAudio.PlayOneShot(collectSound, soundVolume);

        }



        if (winScreenUI != null)

        {

            winScreenUI.SetActive(true);

            StartCoroutine(PlayWinVideoThenShowButton());

        }

    }



    IEnumerator PlayWinVideoThenShowButton()

    {

        VideoPlayer vp = winScreenUI.GetComponentInChildren<VideoPlayer>(true);

        if (vp != null)

        {

            vp.gameObject.SetActive(true);

            vp.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;

            vp.isLooping = false;

            vp.Prepare();



            float prepTimeout = 3f;

            while (!vp.isPrepared && prepTimeout > 0f)

            {

                prepTimeout -= Time.unscaledDeltaTime;

                yield return null;

            }



            vp.Play();



            float videoLen = vp.length > 0 ? (float)vp.length : fallbackWaitTime;

            yield return new WaitForSecondsRealtime(videoLen);

        }

        else

        {

            yield return new WaitForSecondsRealtime(fallbackWaitTime);

        }



        RevealPlayAgain();

    }



    void RevealPlayAgain()

    {

        if (showingPlayAgain) return;

        showingPlayAgain = true;

        if (playAgainButton != null)

        {

            playAgainButton.SetActive(true);

        }

    }



    public void RestartGame()

    {

        Time.timeScale = 1f;



        if (!string.IsNullOrEmpty(introSceneName))

        {

            SceneManager.LoadScene(introSceneName);

        }

        else

        {

            SceneManager.LoadScene(0);

        }

    }

}