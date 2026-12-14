using UnityEngine;

public class CarCheckPoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerRespawn.reachedCarCheckpoint = true;
        }
    }
}