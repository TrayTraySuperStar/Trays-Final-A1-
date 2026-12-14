using UnityEngine;

public class SwordInventory : MonoBehaviour
{
    [Header("Sword Setup")]
    public GameObject swordObject; // Drag "The Sword" here
    public string itemName = "Sword";
    public KeyCode toggleKey = KeyCode.Alpha1; // Press '1' to equip/unequip
    private bool isEquipped = true;
    private Texture2D slotTexture;

    void Start()
    {
        slotTexture = new Texture2D(1, 1);
        slotTexture.SetPixel(0, 0, Color.white);
        slotTexture.Apply();

        if (swordObject != null)
        {
            swordObject.SetActive(isEquipped);
        }
    }

    void Update()
    {
        if (TutorialManager.IsTutorialActive || Time.timeScale == 0f) return;

        if (Input.GetKeyDown(toggleKey))
        {
            isEquipped = !isEquipped;
            if (swordObject != null)
            {
                swordObject.SetActive(isEquipped);
            }
        }
    }

    void OnGUI()
    {
        if (TutorialManager.IsTutorialActive || Time.timeScale == 0f || slotTexture == null) return;

        float slotSize = 85f;
        float x = (Screen.width - slotSize) / 2f;
        float y = Screen.height - slotSize - 25f;

        GUI.color = isEquipped ? new Color(1f, 0.8f, 0.2f, 0.95f) : new Color(0.25f, 0.25f, 0.25f, 0.85f);
        GUI.DrawTexture(new Rect(x - 4, y - 4, slotSize + 8, slotSize + 8), slotTexture);

        GUI.color = new Color(0.12f, 0.12f, 0.12f, 0.9f);
        GUI.DrawTexture(new Rect(x, y, slotSize, slotSize), slotTexture);

        GUI.color = Color.white;
        GUIStyle numStyle = new GUIStyle(GUI.skin.label);
        numStyle.fontSize = 16;
        numStyle.fontStyle = FontStyle.Bold;
        GUI.Label(new Rect(x + 8, y + 4, 30, 25), "1", numStyle);

        GUIStyle itemStyle = new GUIStyle(GUI.skin.label);
        itemStyle.alignment = TextAnchor.MiddleCenter;
        itemStyle.fontSize = 18;
        itemStyle.fontStyle = FontStyle.Bold;
        GUI.color = isEquipped ? Color.white : new Color(0.6f, 0.6f, 0.6f, 1f);
        GUI.Label(new Rect(x, y + 10, slotSize, slotSize - 10), itemName, itemStyle);
    }
}