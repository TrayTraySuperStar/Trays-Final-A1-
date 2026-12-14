using UnityEngine;

using TMPro;



public class TutorialManager : MonoBehaviour

{

    public static bool IsTutorialActive = false;

    private static bool hasShownIntro = false;



    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]

    static void ResetIntroOnPlay()

    {

        hasShownIntro = false;

        IsTutorialActive = false;

    }



    public CanvasGroup panelCanvasGroup;

    public GameObject swordIconUI;

    public MonoBehaviour healthBarScript;

    public TextMeshProUGUI[] textLines;

    public float fadeDuration = 0.4f;



    [Header("Text Size & Spacing")]

    public int titleFontSize = 78;

    public int bodyFontSize = 50;

    public float startY = 110f;

    public float lineSpacing = 120f;



    private string[] lines = new string[]

    {

 "Welcome Player!",

 "This is The LEGO Brick Conquest",

 "The Rules:",

 "Defeat zombies to earn points",

 "The more zombies you defeat the higher your points go up",

 "There are 3 trials: Each stage you must pass each one by trying to get to the end and find the LEGO Brick when you find it you win!"

    };



    private int currentIndex = 0;

    private float[] lineAlphas;

    private float bgAlpha = 1f;

    private bool fadingOutAll = false;

    private Texture2D blackTex;



    void Awake()

    {

        if (hasShownIntro)

        {

            IsTutorialActive = false;

            return;

        }



        IsTutorialActive = true;

        blackTex = new Texture2D(1, 1);

        blackTex.SetPixel(0, 0, Color.black);

        blackTex.Apply();



        lineAlphas = new float[lines.Length];

        lineAlphas[0] = 1f;

    }



    void Start()

    {

        if (panelCanvasGroup != null) panelCanvasGroup.gameObject.SetActive(false);



        if (hasShownIntro)

        {

            if (swordIconUI != null) swordIconUI.SetActive(true);

            if (healthBarScript != null) healthBarScript.enabled = true;

            Time.timeScale = 1f;

            enabled = false;

            return;

        }



        Time.timeScale = 0f;

        if (swordIconUI != null) swordIconUI.SetActive(false);

        if (healthBarScript != null) healthBarScript.enabled = false;

    }



    void Update()

    {

        if (!IsTutorialActive) return;



        float dt = Time.unscaledDeltaTime / Mathf.Max(0.05f, fadeDuration);



        for (int i = 0; i <= currentIndex && i < lineAlphas.Length; i++)

        {

            if (!fadingOutAll && lineAlphas[i] < 1f)

                lineAlphas[i] = Mathf.MoveTowards(lineAlphas[i], 1f, dt);

        }



        if (!fadingOutAll && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))

        {

            if (currentIndex < lines.Length - 1)

                currentIndex++;

            else

                fadingOutAll = true;

        }



        if (fadingOutAll)

        {

            bgAlpha = Mathf.MoveTowards(bgAlpha, 0f, dt);

            for (int i = 0; i < lineAlphas.Length; i++)

                lineAlphas[i] = bgAlpha;



            if (bgAlpha <= 0f)

            {

                if (swordIconUI != null) swordIconUI.SetActive(true);

                if (healthBarScript != null) healthBarScript.enabled = true;

                hasShownIntro = true;

                IsTutorialActive = false;

                Time.timeScale = 1f;

            }

        }

    }



    void OnGUI()

    {

        if (!IsTutorialActive || blackTex == null) return;



        GUI.depth = -100;

        GUI.color = new Color(0f, 0f, 0f, bgAlpha);

        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), blackTex);



        float scale = Screen.height / 1080f;

        float top = startY * scale;

        float step = lineSpacing * scale;



        for (int i = 0; i < lines.Length; i++)

        {

            if (lineAlphas[i] <= 0.01f) continue;



            GUI.color = new Color(1f, 1f, 1f, lineAlphas[i]);

            GUIStyle style = new GUIStyle(GUI.skin.label);

            style.alignment = TextAnchor.MiddleCenter;

            style.fontStyle = FontStyle.Bold;

            style.wordWrap = true;

            style.fontSize = Mathf.RoundToInt((i == 0 ? titleFontSize : bodyFontSize) * scale);



            float boxH = (i == lines.Length - 1 ? 210f : 115f) * scale;

            GUI.Label(new Rect(Screen.width * 0.06f, top + i * step, Screen.width * 0.88f, boxH), lines[i], style);

        }



        if (!fadingOutAll)

        {

            float pulse = 0.45f + 0.55f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4f));

            bool isLastLine = currentIndex >= lines.Length - 1;

            GUI.color = isLastLine

            ? new Color(0.2f, 1f, 0.5f, bgAlpha * pulse)

            : new Color(1f, 0.85f, 0.2f, bgAlpha * pulse);



            GUIStyle hintStyle = new GUIStyle(GUI.skin.label);

            hintStyle.alignment = TextAnchor.MiddleCenter;

            hintStyle.fontStyle = FontStyle.Bold;

            hintStyle.fontSize = Mathf.RoundToInt(30f * scale);



            string prompt = isLastLine ? "▶  CLICK ANYWHERE TO BEGIN YOUR CONQUEST  ◀" : "▼  CLICK ANYWHERE TO CONTINUE  ▼";

            GUI.Label(new Rect(0f, Screen.height - 95f * scale, Screen.width, 65f * scale), prompt, hintStyle);

        }

    }

}