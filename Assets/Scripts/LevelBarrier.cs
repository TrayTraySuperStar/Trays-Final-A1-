using NUnit.Framework;
using UnityEngine;

public class LevelBarrier : MonoBehaviour
{
    public int requiredPoints = 30;

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.points >= requiredPoints)
        {
            Destroy(gameObject);
        }
    }
}
