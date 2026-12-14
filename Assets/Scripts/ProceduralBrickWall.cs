using UnityEngine;



public class ProceduralBrickWall : MonoBehaviour

{

    public Color brickColor1 = new Color(0.68f, 0.36f, 0.16f); // Warm brown/terracotta brick

    public Color brickColor2 = new Color(0.55f, 0.27f, 0.11f); // Darker brick variation

    public Color mortarColor = new Color(0.22f, 0.16f, 0.12f); // Mortar lines

    public Vector2 tiling = new Vector2(6f, 3f);



    void Start()

    {

        Renderer r = GetComponent<Renderer>();

        if (r == null) return;



        Texture2D tex = new Texture2D(256, 256);

        tex.wrapMode = TextureWrapMode.Repeat;

        tex.filterMode = FilterMode.Bilinear;



        int rows = 8;

        int cols = 4;

        int rowH = 256 / rows;

        int colW = 256 / cols;



        for (int y = 0; y < 256; y++)

        {

            int row = y / rowH;

            int localY = y % rowH;

            int offset = (row % 2 == 1) ? colW / 2 : 0;



            for (int x = 0; x < 256; x++)

            {

                int shiftedX = (x + offset) % 256;

                int col = shiftedX / colW;

                int localX = shiftedX % colW;



                // Mortar border (2 pixels)

                if (localY < 2 || localX < 2)

                {

                    tex.SetPixel(x, y, mortarColor);

                }

                else

                {

                    float shade = ((row * 7 + col * 13) % 5) / 4f;

                    Color baseCol = Color.Lerp(brickColor1, brickColor2, shade);

                    if (localY >= rowH - 3) baseCol *= 1.15f; // Top bevel highlight

                    tex.SetPixel(x, y, baseCol);

                }

            }

        }

        tex.Apply();



        Material mat = new Material(r.sharedMaterial);

        if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);

        if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);

        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", Color.white);

        if (mat.HasProperty("_Color")) mat.color = Color.white;

        mat.mainTextureScale = tiling;

        r.material = mat;

    }

}