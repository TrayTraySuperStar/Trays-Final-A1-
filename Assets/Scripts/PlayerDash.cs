using System.Collections;

using UnityEngine;



public class PlayerDash : MonoBehaviour

{

    public static PlayerDash Instance;



    [Header("Car Section Restriction")]

    public bool inCarSection = false;



    [Header("Dash Settings (Left Shift Only)")]

    public KeyCode dashKey = KeyCode.LeftShift;

    public float dashSpeed = 750f;

    public float dashDuration = 0.22f;

    public float dashCooldown = 1.5f;

    public AudioClip dashSound;



    [Header("Gray Running Dust Effect")]

    public Color dustColor = new Color(0.75f, 0.75f, 0.75f, 0.8f);

    public float dustSize = 10f;



    private CharacterController controller;

    private ParticleSystem dustParticles;

    private ParticleSystem.EmissionModule dustEmission;

    private bool isDashing = false;

    private float lastDashTime = -99f;

    private Texture2D boxTex;



    void Awake()

    {

        Instance = this;

        controller = GetComponent<CharacterController>();



        boxTex = new Texture2D(1, 1);

        boxTex.SetPixel(0, 0, Color.white);

        boxTex.Apply();



        CreateGrayDustSystem();

    }



    void CreateGrayDustSystem()

    {

        GameObject dustObj = new GameObject("RunningDustParticles");

        dustObj.transform.SetParent(transform, false);

        dustObj.transform.localPosition = new Vector3(0f, 1f, -2f);



        dustParticles = dustObj.AddComponent<ParticleSystem>();

        var main = dustParticles.main;

        main.simulationSpace = ParticleSystemSimulationSpace.World;

        main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.65f);

        main.startSpeed = new ParticleSystem.MinMaxCurve(10f, 35f);

        main.startSize = new ParticleSystem.MinMaxCurve(dustSize * 0.6f, dustSize * 1.3f);

        main.startColor = dustColor;

        main.gravityModifier = -0.15f;



        var shape = dustParticles.shape;

        shape.shapeType = ParticleSystemShapeType.Sphere;

        shape.radius = 4f;



        var sizeOverLife = dustParticles.sizeOverLifetime;

        sizeOverLife.enabled = true;

        AnimationCurve curve = new AnimationCurve();

        curve.AddKey(0f, 0.5f);

        curve.AddKey(0.4f, 1.1f);

        curve.AddKey(1f, 0f);

        sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, curve);



        var renderer = dustObj.GetComponent<ParticleSystemRenderer>();

        Shader s = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit") ?? Shader.Find("Sprites/Default");

        Material mat = new Material(s);

        mat.color = dustColor;

        renderer.material = mat;



        dustEmission = dustParticles.emission;

        dustEmission.rateOverTime = 0f;

    }



    bool IsBlocked()

    {

        if (!inCarSection || CarCollisionHandler.IsPlayerDead || TutorialManager.IsTutorialActive || Time.timeScale == 0f)

            return true;



        foreach (Canvas c in FindObjectsByType<Canvas>())

        {

            if (c != null && c.gameObject.activeInHierarchy && c.name.ToLower().Contains("gameover"))

                return true;

        }

        return false;

    }



    void Update()

    {

        if (IsBlocked())

        {

            if (dustParticles != null) dustEmission.rateOverTime = 0f;

            return;

        }



        bool moving = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f;

        if (dustParticles != null)

        {

            dustEmission.rateOverTime = isDashing ? 90f : (moving ? 16f : 0f);

        }



        if (isDashing) return;



        if (Input.GetKeyDown(dashKey) && Time.time >= lastDashTime + dashCooldown)

        {

            StartCoroutine(PerformDash());

        }

    }



    IEnumerator PerformDash()

    {

        isDashing = true;

        lastDashTime = Time.time;



        if (dustParticles != null) dustParticles.Emit(28);

        if (dashSound != null) AudioSource.PlayClipAtPoint(dashSound, transform.position);



        float h = Input.GetAxisRaw("Horizontal");

        float v = Input.GetAxisRaw("Vertical");

        Vector3 dashDir = transform.forward;



        if ((Mathf.Abs(h) > 0.01f || Mathf.Abs(v) > 0.01f) && Camera.main != null)

        {

            Vector3 camForward = Camera.main.transform.forward;

            Vector3 camRight = Camera.main.transform.right;

            camForward.y = 0f;

            camRight.y = 0f;

            dashDir = (camForward.normalized * v + camRight.normalized * h).normalized;

            transform.rotation = Quaternion.LookRotation(dashDir);

        }

        else

        {

            dashDir.y = 0f;

            dashDir.Normalize();

        }



        float elapsed = 0f;

        while (elapsed < dashDuration)

        {

            elapsed += Time.deltaTime;

            if (controller != null && controller.enabled)

            {

                controller.Move(dashDir * dashSpeed * Time.deltaTime);

            }

            yield return null;

        }



        isDashing = false;

    }



    void OnGUI()

    {

        if (IsBlocked() || boxTex == null) return;



        float scale = Mathf.Max(1f, Screen.height / 1080f);

        float width = 460f * scale;

        float height = 76f * scale;

        float x = 28f * scale;

        float y = Screen.height - height - (28f * scale);



        float readyPct = Mathf.Clamp01((Time.time - lastDashTime) / dashCooldown);

        bool ready = readyPct >= 1f;



        GUI.color = new Color(0.05f, 0.05f, 0.08f, 0.95f);

        GUI.DrawTexture(new Rect(x - 5 * scale, y - 5 * scale, width + 10 * scale, height + 10 * scale), boxTex);



        GUI.color = isDashing ? new Color(0.2f, 0.9f, 0.4f) : (ready ? new Color(0.95f, 0.45f, 0.05f) : new Color(0.28f, 0.3f, 0.35f));

        GUI.DrawTexture(new Rect(x, y, width * readyPct, height), boxTex);



        GUIStyle style = new GUIStyle(GUI.skin.label)

        {

            alignment = TextAnchor.MiddleCenter,

            fontStyle = FontStyle.Bold,

            fontSize = Mathf.RoundToInt(28f * scale)

        };



        string label = isDashing ? "👟  SPRINTING!" : (ready ? "👟  DASH  [SHIFT]" : "👟  RECHARGING...");



        GUI.color = Color.black;

        GUI.Label(new Rect(x + 2 * scale, y + 2 * scale, width, height), label, style);



        GUI.color = Color.white;

        GUI.Label(new Rect(x, y, width, height), label, style);

    }

}