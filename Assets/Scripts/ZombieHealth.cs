using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ZombieHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public int pointsOnKill = 10;
    public bool isSpawner = false;

    [Header("Optional (Auto-Finds if Empty)")]
    public Slider healthSlider;
    public Image fillImage;

    private float currentHealth;
    private static int totalScore = 0;
    private static TMP_Text cachedScoreTMP;
    private static Text cachedScoreLegacy;

    void Start()
    {
        currentHealth = maxHealth;

        if (healthSlider == null)
        {
            healthSlider = GetComponentInChildren<Slider>(true);
        }

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;

            if (fillImage == null && healthSlider.fillRect != null)
            {
                fillImage = healthSlider.fillRect.GetComponent<Image>();
            }
        }

        UpdateHealthBarColor();
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        UpdateHealthBarColor();

        if (currentHealth <= 0)
        {
            AddPoints(pointsOnKill);

            if (isSpawner)
            {
                CheckUnlockNextSection();
            }

            Destroy(gameObject);
        }
    }

    void UpdateHealthBarColor()
    {
        if (fillImage == null) return;

        float pct = currentHealth / maxHealth;
        if (pct > 0.6f)
            fillImage.color = Color.green;
        else if (pct > 0.3f)
            fillImage.color = new Color(1f, 0.5f, 0f);
        else
            fillImage.color = Color.red;
    }

    void AddPoints(int pts)
    {
        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            gm.AddPoints(pts);
        }

        totalScore += pts;

        if (cachedScoreTMP == null)
        {
            foreach (TMP_Text t in FindObjectsByType<TMP_Text>(FindObjectsSortMode.None))
            {
                if (t.text.Trim() == "0" || t.name.ToLower().Contains("score") || t.name.ToLower().Contains("point"))
                {
                    cachedScoreTMP = t;
                    break;
                }
            }
        }

        if (cachedScoreTMP != null)
        {
            cachedScoreTMP.text = totalScore.ToString();
        }

        if (cachedScoreLegacy == null)
        {
            foreach (Text t in FindObjectsByType<Text>(FindObjectsSortMode.None))
            {
                if (t.text.Trim() == "0" || t.name.ToLower().Contains("score") || t.name.ToLower().Contains("point"))
                {
                    cachedScoreLegacy = t;
                    break;
                }
            }
        }

        if (cachedScoreLegacy != null)
        {
            cachedScoreLegacy.text = totalScore.ToString();
        }
    }

    void LateUpdate()
    {
        if (healthSlider != null)
        {
            bool showBar = Time.timeScale > 0f;
            if (healthSlider.gameObject.activeSelf != showBar)
            {
                healthSlider.gameObject.SetActive(showBar);
            }
        }
    }

    void CheckUnlockNextSection()
    {
        ZombieHealth[] all = FindObjectsByType<ZombieHealth>(FindObjectsSortMode.None);
        foreach (ZombieHealth zh in all)
        {
            if (zh != this && zh.isSpawner && zh.currentHealth > 0)
                return;
        }

        foreach (GameObject obj in FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            string n = obj.name.ToLower();
            if (n.Contains("stronger") || n.Contains("barrier") || n.Contains("gate"))
            {
                obj.SetActive(false);
            }
        }
    }
}