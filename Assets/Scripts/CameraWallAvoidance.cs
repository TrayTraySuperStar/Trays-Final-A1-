using UnityEngine;



public class CameraWallAvoidance : MonoBehaviour

{

    public Transform playerTarget;       // Drag your Player here

    public Vector3 headOffset = new Vector3(0f, 3.5f, 0f);

    public float minDistanceFromPlayer = 2.0f;

    public float cameraRadius = 0.4f;

    public float smoothSpeed = 20f;



    private float defaultDistance;

    private Vector3 defaultLocalDir;



    void Start()

    {

        if (playerTarget == null && transform.parent != null)

            playerTarget = transform.parent;



        if (playerTarget != null)

        {

            Vector3 pivot = playerTarget.position + headOffset;

            Vector3 toCam = transform.position - pivot;

            defaultDistance = toCam.magnitude;

            defaultLocalDir = playerTarget.InverseTransformDirection(toCam.normalized);

        }

    }



    void LateUpdate()

    {

        if (playerTarget == null || defaultDistance <= 0.1f) return;



        Vector3 pivot = playerTarget.position + headOffset;

        Vector3 desiredDir = playerTarget.TransformDirection(defaultLocalDir);

        float targetDistance = defaultDistance;



        // Check if any wall is between the player and the camera

        if (Physics.SphereCast(pivot, cameraRadius, desiredDir, out RaycastHit hit, defaultDistance, ~0, QueryTriggerInteraction.Ignore))

        {

            if (hit.transform.root != playerTarget.root)

            {

                targetDistance = Mathf.Clamp(hit.distance - 0.2f, minDistanceFromPlayer, defaultDistance);

            }

        }



        Vector3 targetPos = pivot + desiredDir * targetDistance;

        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * smoothSpeed);

    }

}