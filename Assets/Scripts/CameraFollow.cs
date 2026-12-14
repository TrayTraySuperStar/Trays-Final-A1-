using UnityEngine;



public class CameraFollow : MonoBehaviour

{

    public Transform target;

    public float distance = 180f;

    public float minDistance = 25f;      // Closest the camera gets when backed against a wall

    public float cameraRadius = 5f;      // Prevents clipping into wall edges

    public float mouseSensitivity = 3f;

    public float smoothSpeed = 10f;

    public float minPitch = -10f;

    public float maxPitch = 65f;



    private float currentYaw = 0f;

    private float currentPitch = 25f;



    void Start()

    {

        if (target != null)

        {

            currentYaw = target.eulerAngles.y;

        }

    }



    void LateUpdate()

    {

        if (target == null) return;



        if (Input.GetMouseButton(1))

        {

            currentYaw += Input.GetAxis("Mouse X") * mouseSensitivity;

            currentPitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

            currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);

        }



        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);

        Vector3 lookTarget = target.position + Vector3.up * 25f;

        Vector3 dirFromTarget = rotation * Vector3.back;

        float adjustedDistance = distance;



        // Check for solid walls between the player and the camera (ignores triggers like TowerWind!)

        if (Physics.SphereCast(lookTarget, cameraRadius, dirFromTarget, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Ignore))

        {

            if (hit.transform.root != target.root)

            {

                adjustedDistance = Mathf.Clamp(hit.distance - 2f, minDistance, distance);

            }

        }



        Vector3 desiredPosition = lookTarget + dirFromTarget * adjustedDistance;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        transform.LookAt(lookTarget);

    }

}