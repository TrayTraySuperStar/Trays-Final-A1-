using UnityEngine;

public class FlashingLights : MonoBehaviour
{
    public Material lightMaterial;
    public Color colorA = Color.yellow;
    public Color colorB = Color.blue;
    public float flashSpeed = 2f;

    void Update()
    {
        if (lightMaterial == null) return;

        bool isFirstColor = Mathf.FloorToInt(Time.time * flashSpeed) % 2 == 0;
        Color activeColor = isFirstColor ? colorA : colorB;

        lightMaterial.SetColor("_BaseColor", activeColor);
        lightMaterial.EnableKeyword("_EMISSION");
        lightMaterial.SetColor("_EmissionColor", activeColor * 2.5f);
    }
}