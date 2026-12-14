using UnityEngine;



public class SmoothCameraFollow : MonoBehaviour

{

    [Header("Target & Distance")]

    public Transform target;

    public float distance = 60f;

    public float heightOffset = 14f;



    [Header("Fast & Snappy Smoothness")]

    public float horizontalFollowSmooth = 35f;

    public float verticalFollowSmooth = 14f;

    public float rotationSmooth = 32f;



    [Header("Fast Mouse Orbit Controls")]

    public bool holdRightClickToOrbit = true;

    public float mouseSensitivityX = 6.5f;

    public float mouseSensitivityY = 4.5f;

    public float minPitch = 8f;

    public float maxPitch = 65f;



    private float yaw = 180f;

    private float pitch = 24f;

    private float smoothedYaw;

    private float smoothedPitch;

    private Vector3 currentFollowPos;



    void Start()

    {

        if (target == null)

        {

            CharacterController cc = FindFirstObjectByType<CharacterController>();

            if (cc != null) target = cc.transform;

        }



        Vector3 angles = transform.eulerAngles;

        yaw = angles.y;

        pitch = Mathf.Clamp(angles.x > 180f ? angles.x - 360f : angles.x, minPitch, maxPitch);

        smoothedYaw = yaw;

        smoothedPitch = pitch;



        if (target != null)

        {

            currentFollowPos = target.position + Vector3.up * heightOffset;

        }

    }



    void LateUpdate()

    {

        if (target == null || TutorialManager.IsTutorialActive || Time.timeScale == 0f) return;



        bool canOrbit = !holdRightClickToOrbit || Input.GetMouseButton(1);

        if (canOrbit)

        {

            yaw += Input.GetAxis("Mouse X") * mouseSensitivityX;

            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivityY;

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        }



        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (Mathf.Abs(scroll) > 0.001f)

        {

            distance = Mathf.Clamp(distance - scroll * 55f, 25f, 140f);

        }



        float rotLerp = 1f - Mathf.Exp(-rotationSmooth * Time.deltaTime);

        smoothedYaw = Mathf.LerpAngle(smoothedYaw, yaw, rotLerp);

        smoothedPitch = Mathf.Lerp(smoothedPitch, pitch, rotLerp);



        Vector3 targetPivot = target.position + Vector3.up * heightOffset;

        float hLerp = 1f - Mathf.Exp(-horizontalFollowSmooth * Time.deltaTime);

        float vLerp = 1f - Mathf.Exp(-verticalFollowSmooth * Time.deltaTime);



        currentFollowPos.x = Mathf.Lerp(currentFollowPos.x, targetPivot.x, hLerp);

        currentFollowPos.z = Mathf.Lerp(currentFollowPos.z, targetPivot.z, hLerp);

        currentFollowPos.y = Mathf.Lerp(currentFollowPos.y, targetPivot.y, vLerp);



        Quaternion rot = Quaternion.Euler(smoothedPitch, smoothedYaw, 0f);

        transform.position = currentFollowPos - (rot * Vector3.forward * distance);

        transform.rotation = rot;

    }

}