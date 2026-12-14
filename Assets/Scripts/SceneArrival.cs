using NUnit.Framework;
using UnityEngine;

public class ScreenArrivalAction : MonoBehaviour
{
    [Header("Object Placement")]
    public GameObject objectToPlace;
    public Transform placementPoint;
    public AudioSource audioSource;

    private bool dismissed = false;

    void Start()
    {
        if (objectToPlace != null)
            objectToPlace.SetActive(true);

        if (audioSource != null)
            audioSource.Play();
    }

    void Update()
    {
        if (!dismissed && Input.GetMouseButtonDown(0))
        {
            dismissed = true;
            if (objectToPlace != null)
                objectToPlace.SetActive(false);
        }
    }
}
