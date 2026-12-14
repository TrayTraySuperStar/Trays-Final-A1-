using UnityEngine;
 
public class IntroSkipOnSpawn : MonoBehaviour
{
    public static bool hasDiedOnce = false;
    public PlayerMovement movementScript;
 
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetFlag()
    {
        hasDiedOnce = false;
    }
 
    void Update()
    {
        if (hasDiedOnce)
        {
            Time.timeScale = 1f;
            if (movementScript != null) movementScript.enabled = true;
            gameObject.SetActive(false);
        }
    }
}
