using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public TextMeshProUGUI scoreText;
    public int points = 0;

    void Awake()
    {
        instance = this;
        points = 0;
    }

    void Start()
    {
        if (scoreText == null)
        {
            foreach (TextMeshProUGUI t in FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None))
            {
                if (t.text.Trim() == "0" || t.name.ToLower().Contains("score") || t.name.ToLower().Contains("point"))
                {
                    scoreText = t;
                    break;
                }
            }
        }

        UpdateScoreUI();
    }

    public void AddPoints(int amount)
    {
        points += amount;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = points.ToString();
        }
    }
}