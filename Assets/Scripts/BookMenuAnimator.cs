using UnityEngine;



public class BookMenuAnimator : MonoBehaviour

{

    public Color inkWashTint = new Color(0.06f, 0.08f, 0.16f, 0.35f);

    public Color inkBlotColor = new Color(0.05f, 0.07f, 0.14f, 0.55f);

    public int inkDropCount = 22;

    public float driftSpeed = 45f;



    private struct InkDrop

    {

        public float x, y, size, speed, pulseOffset;

    }



    private InkDrop[] drops;

    private Texture2D tex;



    void Awake()

    {

        tex = new Texture2D(1, 1);

        tex.SetPixel(0, 0, Color.white);

        tex.Apply();



        drops = new InkDrop[inkDropCount];

        for (int i = 0; i < inkDropCount; i++)

        {

            drops[i] = new InkDrop

            {

                x = Random.Range(0f, Screen.width),

                y = Random.Range(0f, Screen.height),

                size = Random.Range(18f, 68f),

                speed = Random.Range(driftSpeed * 0.5f, driftSpeed * 1.4f),

                pulseOffset = Random.Range(0f, 6.28f)

            };

        }

    }



    void Update()

    {

        float dt = Time.unscaledDeltaTime;

        for (int i = 0; i < drops.Length; i++)

        {

            drops[i].y += drops[i].speed * dt;

            if (drops[i].y > Screen.height + 80f)

            {

                drops[i].y = -80f;

                drops[i].x = Random.Range(0f, Screen.width);

            }

        }

    }



    void OnGUI()

    {

        if (tex == null) return;



        float scale = Mathf.Max(1f, Screen.height / 1080f);

        float t = Time.unscaledTime;



        GUI.color = inkWashTint;

        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), tex);



        for (int i = 0; i < drops.Length; i++)

        {

            InkDrop d = drops[i];

            float pulse = 1f + Mathf.Sin(t * 2f + d.pulseOffset) * 0.18f;

            float s = d.size * scale * pulse;



            GUI.color = inkBlotColor;

            GUI.DrawTexture(new Rect(d.x - s * 0.5f, d.y - s * 0.5f, s, s), tex);



            float sub = s * 0.35f;

            GUI.DrawTexture(new Rect(d.x + s * 0.45f, d.y - s * 0.35f, sub, sub), tex);

        }

    }

}