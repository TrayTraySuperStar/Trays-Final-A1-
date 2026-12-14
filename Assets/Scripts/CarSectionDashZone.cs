using UnityEngine;



public class CarSectionDashZone : MonoBehaviour

{

    void OnTriggerEnter(Collider other)

    {

        if (other.GetComponent<CharacterController>() != null || other.CompareTag("Player"))

        {

            if (PlayerDash.Instance != null) PlayerDash.Instance.inCarSection = true;

        }

    }



    void OnTriggerExit(Collider other)

    {

        if (other.GetComponent<CharacterController>() != null || other.CompareTag("Player"))

        {

            if (PlayerDash.Instance != null) PlayerDash.Instance.inCarSection = false;

        }

    }

}