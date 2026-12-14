using UnityEngine;



public class StartScreenAnimator : MonoBehaviour

{

    [Header("LEGO Bricks & Flash Background")]

    public int legoBrickCount = 26;

    public float fallSpeed = 140f;

    public float flashDuration = 0.55f;



    private struct LegoBrick

    {

        public float x, y, w, h, speed;

        public Color color;

    }



    private LegoBrick[] bricks;

    private Texture2D tex;

    private float flashAlpha = 1f;



    private Color[] legoPalette = new Color[]

    {

 new Color(0.95f, 0.15f, 0.15f, 0.85f),

 new Color(1.00f, 0.82f, 0.05f, 0.85f),

 new Color(0.10f, 0.45f, 0.95f, 0.85f),

 new Color(0.12f, 0.78f, 0.25f, 0.85f),

 new Color(1.00f, 0.48f, 0.05f, 0.85f)

    };



    void Awake()

    {

        tex = new Texture2D(1, 1);

        tex.SetPixel(0, 0, Color.white);

        tex.Apply();



        bricks = new LegoBrick[legoBrickCount];

        for (int i = 0; i < legoBrickCount; i++)

        {

            bricks[i] = new LegoBrick

            {

                x = Random.Range(0f, Screen.width),

                y = Random.Range(-Screen.height, Screen.height),

                w = Random.Range(55f, 120f),

                h = Random.Range(32f, 60f),

                speed = Random.Range(fallSpeed * 0.7f, fallSpeed * 1.5f),

                color = legoPalette[i % legoPalette.Length]

            };

        }

    }



    void OnEnable()

    {

        flashAlpha = 1f;

    }



    void Update()

    {

        float dt = Time.unscaledDeltaTime;



        if (flashAlpha > 0f)

            flashAlpha = Mathf.MoveTowards(flashAlpha, 0f, dt / Mathf.Max(0.1f, flashDuration));



        if (Input.GetMouseButtonDown(0))

            flashAlpha = 0.85f;



        for (int i = 0; i < bricks.Length; i++)

        {

            bricks[i].y += bricks[i].speed * dt;

            if (bricks[i].y > Screen.height + 60f)

            {

                bricks[i].y = -60f;

                bricks[i].x = Random.Range(0f, Screen.width);

            }

        }

    }



    void OnGUI()

    {

        if (tex == null) return;



        for (int i = 0; i < bricks.Length; i++)

        {

            LegoBrick b = bricks[i];

            GUI.color = b.color;

            GUI.DrawTexture(new Rect(b.x, b.y, b.w, b.h), tex);



            float studW = b.w * 0.24f;

            float studH = b.h * 0.24f;

            GUI.DrawTexture(new Rect(b.x + b.w * 0.18f, b.y - studH, studW, studH), tex);

            GUI.DrawTexture(new Rect(b.x + b.w * 0.58f, b.y - studH, studW, studH), tex);

        }



        if (flashAlpha > 0.01f)

        {

            GUI.color = new Color(1f, 0.96f, 0.82f, flashAlpha * 0.65f);

            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), tex);

        }

    }

}