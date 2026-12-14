using System.Collections;

using System.Collections.Generic;

using UnityEngine;

using TMPro;



public class ZombiePointGate : MonoBehaviour

{

    public static ZombiePointGate Instance;



    [Header("Points & Next Zone Goal")]

    public int currentPoints = 0;

    public int pointsRequiredForCarStage = 3500;

    public int pointsPerZombieKill = 350;

    public bool resetPointsOnDeath = true;



    [Header("Faded Barrier & Wall Texts")]

    public GameObject carStageBarrier;

    public TextMeshPro barrierText;

    public TextMeshPro extraMissionText;

    public Color barrierTint = new Color(0.85f, 0.85f, 0.85f, 0.35f);

    public float fadeOutDuration = 1.2f;

    public AudioClip unlockSound;

    public string trialCompleteMessage = "TRIAL COMPLETE!";

    public float bannerDuration = 3.5f;

    public GameObject playerSword;

    public GameObject swordIconUI;



    private bool gateUnlocked, enteredNextZone, hasPassedBarrier;

    private float trialBannerTimer;

    private Texture2D boxTex;

    private HashSet<ZombieHealth> trackedZombies = new HashSet<ZombieHealth>();

    private Vector3 barrierWorldCenter;

    private List<Material> barrierMaterials = new List<Material>();

    private Dictionary<ZombieHealth, Vector3> initialZombiePositions = new Dictionary<ZombieHealth, Vector3>();



    void Awake()

    {

        Instance = this;

        boxTex = new Texture2D(1, 1);

        boxTex.SetPixel(0, 0, Color.white);

        boxTex.Apply();

    }



    void Start()

    {

        if (barrierText == null)

        {

            GameObject t1 = GameObject.Find("MissionBarrierText1");

            if (t1 != null) barrierText = t1.GetComponent<TextMeshPro>();

        }



        if (extraMissionText == null)

        {

            GameObject t2 = GameObject.Find("BarrierMissonText");

            if (t2 != null) extraMissionText = t2.GetComponent<TextMeshPro>();

        }



        foreach (ZombieHealth z in FindObjectsByType<ZombieHealth>())

            if (z != null && !z.name.Contains("(Clone)")) initialZombiePositions[z] = z.transform.position;



        SetupFadedBarrier();

        UpdateWallSignText();

    }



    void SetupFadedBarrier()

    {

        if (carStageBarrier == null) return;

        Collider col = carStageBarrier.GetComponentInChildren<Collider>();

        barrierWorldCenter = col != null ? col.bounds.center : carStageBarrier.transform.position;



        foreach (Renderer r in carStageBarrier.GetComponentsInChildren<Renderer>(true))

        {

            r.enabled = true;

            Shader s = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            Material mat = new Material(s);



            if (mat.HasProperty("_Surface")) { mat.SetFloat("_Surface", 1f); mat.renderQueue = 3000; }

            else if (mat.HasProperty("_Mode")) { mat.SetFloat("_Mode", 3f); mat.renderQueue = 3000; }



            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);

            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);

            mat.SetInt("_ZWrite", 0);

            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");

            mat.EnableKeyword("_ALPHABLEND_ON");



            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", barrierTint);

            if (mat.HasProperty("_Color")) mat.color = barrierTint;



            r.material = mat;

            barrierMaterials.Add(mat);

        }

    }



    void Update()

    {

        if (!gateUnlocked)

        {

            ZombieHealth[] living = FindObjectsByType<ZombieHealth>();

            HashSet<ZombieHealth> aliveSet = new HashSet<ZombieHealth>();



            foreach (ZombieHealth z in living)

                if (z != null && z.gameObject.activeInHierarchy) { aliveSet.Add(z); trackedZombies.Add(z); }



            int killed = 0;

            List<ZombieHealth> dead = new List<ZombieHealth>();



            foreach (ZombieHealth z in trackedZombies)

                if (z == null || !aliveSet.Contains(z)) { killed++; dead.Add(z); }



            foreach (ZombieHealth z in dead) trackedZombies.Remove(z);



            if (killed > 0) AddZombiePoints(killed * pointsPerZombieKill);

        }



        if (trialBannerTimer > 0f) trialBannerTimer -= Time.deltaTime;



        if (gateUnlocked && !enteredNextZone)

        {

            Vector2 playerXZ = new Vector2(transform.position.x, transform.position.z);

            Vector2 barrierXZ = new Vector2(barrierWorldCenter.x, barrierWorldCenter.z);

            float flatDist = Vector2.Distance(playerXZ, barrierXZ);



            if (flatDist <= 160f || carStageBarrier == null)

            {

                hasPassedBarrier = true;

                enteredNextZone = true;

            }

        }

    }



    public void AddZombiePoints(int amount = -1)

    {

        if (gateUnlocked) return;

        currentPoints += amount > 0 ? amount : pointsPerZombieKill;



        if (currentPoints >= pointsRequiredForCarStage) { currentPoints = pointsRequiredForCarStage; UnlockNextZone(); }

        else UpdateWallSignText();

    }



    public void OnPlayerDiedToZombies()

    {

        trackedZombies.Clear();

        foreach (ZombieHealth z in FindObjectsByType<ZombieHealth>())

        {

            if (z == null) continue;

            if (z.name.Contains("(Clone)")) Destroy(z.gameObject);

            else

            {

                z.SendMessage("Start", SendMessageOptions.DontRequireReceiver);

                if (initialZombiePositions.ContainsKey(z)) z.transform.position = initialZombiePositions[z];

            }

        }



        if (resetPointsOnDeath && !gateUnlocked) { currentPoints = 0; UpdateWallSignText(); }

    }



    void UpdateWallSignText()

    {

        if (barrierText != null) barrierText.text = Mathf.Max(0, pointsRequiredForCarStage - currentPoints) + " points untill next zone";

    }



    void UnlockNextZone()

    {

        if (gateUnlocked) return;



        if (playerSword != null) playerSword.SetActive(false);

        if (swordIconUI != null) swordIconUI.SetActive(false);



        PlayerAttack pa = FindAnyObjectByType<PlayerAttack>();

        if (pa != null) pa.RemoveSwordAfterZombies();



        gateUnlocked = true;

        trialBannerTimer = bannerDuration;



        foreach (MonoBehaviour mb in FindObjectsByType<MonoBehaviour>())

            if (mb != null && mb.GetType().Name.Contains("ZombieSpawner")) { mb.enabled = false; mb.gameObject.SetActive(false); }



        foreach (ZombieHealth z in FindObjectsByType<ZombieHealth>())

            if (z != null) Destroy(z.gameObject);



        if (carStageBarrier != null)

            foreach (Collider c in carStageBarrier.GetComponentsInChildren<Collider>(true)) c.enabled = false;



        if (unlockSound != null)

            AudioSource.PlayClipAtPoint(unlockSound, Camera.main != null ? Camera.main.transform.position : transform.position);



        StartCoroutine(FadeOutBarrierAndTexts());

    }



    IEnumerator FadeOutBarrierAndTexts()

    {

        float t = 0f;

        Color c1 = barrierText != null ? barrierText.color : Color.white;

        Color c2 = extraMissionText != null ? extraMissionText.color : Color.white;



        while (t < 1f)

        {

            t += Time.deltaTime / Mathf.Max(0.1f, fadeOutDuration);

            float a = 1f - Mathf.Clamp01(t);



            foreach (Material m in barrierMaterials)

            {

                if (m == null) continue;

                Color c = barrierTint; c.a = barrierTint.a * a;

                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);

                if (m.HasProperty("_Color")) m.color = c;

            }



            if (barrierText != null) { Color tc = c1; tc.a = a; barrierText.color = tc; }

            if (extraMissionText != null) { Color tc = c2; tc.a = a; extraMissionText.color = tc; }



            yield return null;

        }



        if (carStageBarrier != null) carStageBarrier.SetActive(false);

        if (barrierText != null) barrierText.gameObject.SetActive(false);

        if (extraMissionText != null) extraMissionText.gameObject.SetActive(false);

    }



    void OnGUI()

    {

        if (TutorialManager.IsTutorialActive || CarCollisionHandler.IsPlayerDead || Time.timeScale == 0f || boxTex == null) return;



        float scale = Mathf.Max(1f, Screen.height / 1080f);



        if (!enteredNextZone)

        {

            float w = 540f * scale, h = 76f * scale, x = Screen.width - w - (28f * scale), y = 28f * scale;



            GUI.color = new Color(0.05f, 0.05f, 0.08f, 0.92f);

            GUI.DrawTexture(new Rect(x - 4 * scale, y - 4 * scale, w + 8 * scale, h + 8 * scale), boxTex);



            GUI.color = gateUnlocked ? Color.cyan : new Color(1f, 0.78f, 0.08f);

            GUI.DrawTexture(new Rect(x, y, w * Mathf.Clamp01((float)currentPoints / pointsRequiredForCarStage), h), boxTex);



            GUIStyle s = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = Mathf.RoundToInt(26f * scale) };

            string labelText = gateUnlocked ? "NEXT ZONE UNLOCKED!" : "POINTS: " + currentPoints + " / " + pointsRequiredForCarStage;



            GUI.color = Color.black;

            GUI.Label(new Rect(x + 2 * scale, y + 2 * scale, w, h), labelText, s);



            GUI.color = Color.white;

            GUI.Label(new Rect(x, y, w, h), labelText, s);

        }



        if (trialBannerTimer > 0f)

        {

            float p = 1f - (trialBannerTimer / bannerDuration);

            float a = p < 0.15f ? p / 0.15f : (p > 0.8f ? (1f - p) / 0.2f : 1f);

            float pulse = 1f + Mathf.Sin(Time.time * 8f) * 0.06f;



            float bw = 760f * scale * pulse, bh = 140f * scale * pulse, bx = (Screen.width - bw) * 0.5f, by = Screen.height * 0.28f - bh * 0.5f;



            GUI.color = new Color(0.1f, 0.85f, 0.45f, 0.95f * a);

            GUI.DrawTexture(new Rect(bx, by, bw, bh), boxTex);



            GUI.color = new Color(1f, 1f, 1f, a);

            GUIStyle bs = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = Mathf.RoundToInt(48f * scale * pulse) };

            GUI.Label(new Rect(bx, by, bw, bh), trialCompleteMessage + "\nNEXT ZONE UNLOCKED!", bs);

        }

    }

}