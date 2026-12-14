using UnityEngine;

using UnityEngine.UI;

using UnityEngine.EventSystems;

using TMPro;

using System.Collections;

using System.Collections.Generic;



public class PauseManager : MonoBehaviour

{

    [Header("Drag Your Sounds Here")]

    public AudioClip hoverSound;

    public AudioClip settingsClickSound, resumeClickSound, saveClickSound, howToPlayClickSound, pauseMenuMusic;



    private GameObject pauseMenuPanel, howToPlayPanel, settingsButton;

    private TMP_Text saveFeedbackText;

    private AudioSource uiAudioSource, pauseMusicSource;

    private List<AudioSource> pausedSources = new List<AudioSource>();

    private List<AudioSource> mutedSources = new List<AudioSource>();



    void Start()

    {

        uiAudioSource = gameObject.AddComponent<AudioSource>();

        uiAudioSource.ignoreListenerPause = true;

        uiAudioSource.playOnAwake = false;



        pauseMusicSource = gameObject.AddComponent<AudioSource>();

        pauseMusicSource.ignoreListenerPause = true;

        pauseMusicSource.loop = true;

        pauseMusicSource.playOnAwake = false;



        pauseMenuPanel = FindInScene("Pause Menu");

        settingsButton = FindInScene("Button");

        GameObject oldPanel = FindInScene("Panel");

        if (oldPanel != null) oldPanel.SetActive(false);



        if (settingsButton != null)

        {

            RectTransform rt = settingsButton.GetComponent<RectTransform>();

            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1, 0);

            rt.anchoredPosition = new Vector2(-60, 60);

            rt.sizeDelta = new Vector2(460, 130);

            rt.localRotation = Quaternion.identity;

            TMP_Text t = settingsButton.GetComponentInChildren<TMP_Text>();

            if (t != null) { t.text = "Settings"; t.fontSize = 60; t.fontStyle = FontStyles.Bold; t.color = Color.black; }

            SetupButton(settingsButton, OpenPauseMenu);

        }



        GameObject r = FindInScene("Resume text"); if (r != null) SetupButton(r, ResumeGame);

        GameObject s = FindInScene("Save text"); if (s != null) SetupButton(s, SaveGame);

        GameObject h = FindInScene("How to play text"); if (h != null) SetupButton(h, ToggleHowToPlay);



        if (pauseMenuPanel != null)

        {

            GameObject msgObj = new GameObject("SaveMsg", typeof(RectTransform));

            msgObj.transform.SetParent(this.transform, false);

            saveFeedbackText = msgObj.AddComponent<TextMeshProUGUI>();

            saveFeedbackText.text = "Save Successful!";

            saveFeedbackText.fontSize = 130;

            saveFeedbackText.fontStyle = FontStyles.Bold;

            saveFeedbackText.color = new Color(0.1f, 1f, 0.2f, 1f);

            saveFeedbackText.alignment = TextAlignmentOptions.Center;

            RectTransform mRt = saveFeedbackText.rectTransform;

            mRt.anchorMin = mRt.anchorMax = mRt.pivot = new Vector2(0.5f, 0.5f);

            mRt.sizeDelta = new Vector2(1600, 300);

            mRt.anchoredPosition = Vector2.zero;

            mRt.rotation = Quaternion.identity;

            msgObj.SetActive(false);

        }



        BuildHowToPlayScreen();

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);

        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);

    }



    void BuildHowToPlayScreen()

    {

        howToPlayPanel = new GameObject("HowToPlayScreen", typeof(RectTransform), typeof(Image));

        howToPlayPanel.transform.SetParent(this.transform, false);

        RectTransform pRt = howToPlayPanel.GetComponent<RectTransform>();

        pRt.anchorMin = Vector2.zero; pRt.anchorMax = Vector2.one; pRt.offsetMin = pRt.offsetMax = Vector2.zero;

        howToPlayPanel.GetComponent<Image>().color = Color.black;



        GameObject txtObj = new GameObject("RulesBodyText", typeof(RectTransform));

        txtObj.transform.SetParent(howToPlayPanel.transform, false);

        TMP_Text rules = txtObj.AddComponent<TextMeshProUGUI>();

        rules.text = "Defeat zombies to earn points\n\nThe more zombies you defeat the higher your points go up\n\nThere are 3 trials: Each stage you must pass each one by trying to get to the end and find the LEGO Brick when you find it you win!";

        rules.fontSize = 72; rules.fontStyle = FontStyles.Bold; rules.color = Color.white;

        rules.alignment = TextAlignmentOptions.Center; rules.textWrappingMode = TextWrappingModes.Normal;

        RectTransform tRt = rules.rectTransform;

        tRt.anchorMin = tRt.anchorMax = tRt.pivot = new Vector2(0.5f, 0.5f);

        tRt.sizeDelta = new Vector2(2600, 1200); tRt.anchoredPosition = Vector2.zero;



        GameObject bObj = new GameObject("BackBtn", typeof(RectTransform), typeof(Image), typeof(Button));

        bObj.transform.SetParent(howToPlayPanel.transform, false);

        RectTransform bRt = bObj.GetComponent<RectTransform>();

        bRt.anchorMin = bRt.anchorMax = bRt.pivot = new Vector2(1, 1);

        bRt.anchoredPosition = new Vector2(-60, -60); bRt.sizeDelta = new Vector2(360, 120);



        GameObject btObj = new GameObject("BackText", typeof(RectTransform));

        btObj.transform.SetParent(bObj.transform, false);

        TMP_Text bt = btObj.AddComponent<TextMeshProUGUI>();

        bt.text = "Back"; bt.fontSize = 55; bt.fontStyle = FontStyles.Bold; bt.color = Color.black;

        bt.alignment = TextAlignmentOptions.Center;

        bt.rectTransform.anchorMin = Vector2.zero; bt.rectTransform.anchorMax = Vector2.one;

        bt.rectTransform.offsetMin = bt.rectTransform.offsetMax = Vector2.zero;

        SetupButton(bObj, ToggleHowToPlay);

    }



    void SetupButton(GameObject obj, UnityEngine.Events.UnityAction action)

    {

        Button btn = obj.GetComponent<Button>() ?? obj.AddComponent<Button>();

        btn.onClick.RemoveAllListeners();

        btn.onClick.AddListener(action);

        UIHoverFlash hover = obj.GetComponent<UIHoverFlash>() ?? obj.AddComponent<UIHoverFlash>();

        hover.manager = this;

    }



    GameObject FindInScene(string n)

    {

        foreach (Transform t in Resources.FindObjectsOfTypeAll<Transform>())

            if (t.name == n && t.gameObject.scene.IsValid()) return t.gameObject;

        return null;

    }



    public void PlayHoverSound() { PlaySound(hoverSound); }

    public void PlaySound(AudioClip c) { if (uiAudioSource != null && c != null) uiAudioSource.PlayOneShot(c); }



    public void OpenPauseMenu()

    {

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);

        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);

        if (settingsButton != null) settingsButton.SetActive(false);

        Time.timeScale = 0f;



        pausedSources.Clear(); mutedSources.Clear();

        foreach (AudioSource src in FindObjectsByType<AudioSource>())

        {

            if (src == uiAudioSource || src == pauseMusicSource) continue;

            if (src.isPlaying) { src.Pause(); pausedSources.Add(src); }

            if (!src.mute) { src.mute = true; mutedSources.Add(src); }

        }

        PlaySound(settingsClickSound);

        if (pauseMenuMusic != null) { pauseMusicSource.clip = pauseMenuMusic; pauseMusicSource.Play(); }

    }



    public void ResumeGame()

    {

        PlaySound(resumeClickSound);

        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);

        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);

        if (settingsButton != null) settingsButton.SetActive(true);

        if (pauseMusicSource.isPlaying) pauseMusicSource.Stop();



        foreach (AudioSource src in mutedSources) if (src != null) src.mute = false;

        mutedSources.Clear();

        foreach (AudioSource src in pausedSources) if (src != null) src.UnPause();

        pausedSources.Clear();

        Time.timeScale = 1f;

    }



    public void SaveGame()

    {

        PlaySound(saveClickSound);

        GameObject p = GameObject.FindGameObjectWithTag("Player");

        if (p != null) { PlayerPrefs.SetFloat("PlayerX", p.transform.position.x); PlayerPrefs.SetFloat("PlayerY", p.transform.position.y); PlayerPrefs.SetFloat("PlayerZ", p.transform.position.z); }

        PlayerPrefs.Save();

        if (saveFeedbackText != null) { StopAllCoroutines(); StartCoroutine(ShowSaveMsg()); }

    }



    IEnumerator ShowSaveMsg() { saveFeedbackText.gameObject.SetActive(true); yield return new WaitForSecondsRealtime(2f); saveFeedbackText.gameObject.SetActive(false); }



    public void ToggleHowToPlay()

    {

        PlaySound(howToPlayClickSound);

        if (howToPlayPanel != null) { bool o = !howToPlayPanel.activeSelf; howToPlayPanel.SetActive(o); if (pauseMenuPanel != null) pauseMenuPanel.SetActive(!o); }

    }

}



public class UIHoverFlash : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler

{

    public PauseManager manager;

    private TMP_Text txt;

    private Color origColor;

    private Vector3 origScale;

    private bool hovering = false;



    void Awake()

    {

        txt = GetComponentInChildren<TMP_Text>();

        if (txt != null) origColor = txt.color;

        origScale = transform.localScale;

    }



    void OnEnable() { hovering = false; ResetVisuals(); }

    void OnDisable() { hovering = false; ResetVisuals(); }



    public void OnPointerEnter(PointerEventData e)

    {

        hovering = true;

        if (manager != null) manager.PlayHoverSound();

    }



    public void OnPointerExit(PointerEventData e)

    {

        hovering = false;

        ResetVisuals();

    }



    void Update()

    {

        if (!hovering || txt == null) return;

        float pulse = (Mathf.Sin(Time.unscaledTime * 10f) + 1f) * 0.5f;

        txt.color = Color.Lerp(origColor, Color.white, pulse);

        transform.localScale = origScale * Mathf.Lerp(1f, 1.08f, pulse);

    }



    void ResetVisuals()

    {

        if (txt != null) txt.color = origColor;

        transform.localScale = origScale;

    }

}