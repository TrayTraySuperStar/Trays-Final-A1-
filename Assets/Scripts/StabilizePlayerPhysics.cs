using UnityEngine;



public class StabilizePlayerPhysics : MonoBehaviour

{

    private Rigidbody rb;

    private CharacterController cc;



    private void Start()

    {

        rb = GetComponent<Rigidbody>();

        cc = GetComponent<CharacterController>();



        if (rb != null)

        {

            // Keep Rigidbody active for triggers/collisions, but stop it from fighting CharacterController

            rb.isKinematic = true;

            rb.useGravity = false;

            rb.constraints = RigidbodyConstraints.FreezeAll;

        }

    }



    private void FixedUpdate()

    {

        if (rb != null && cc != null && rb.isKinematic)

        {

            rb.MovePosition(transform.position);

            rb.MoveRotation(transform.rotation);

        }

    }

}