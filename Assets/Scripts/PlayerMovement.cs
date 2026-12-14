using UnityEngine;



public class PlayerMovement : MonoBehaviour

{

    [Header("Movement Settings")]

    public float moveSpeed = 6f;

    public float turnSpeed = 15f;

    public float jumpHeight = 1.5f;

    public float gravity = -19.62f;



    [Header("Smooth Jump Feel")]

    public float coyoteTime = 0.15f;

    public float jumpBufferTime = 0.15f;



    [Header("Leg Swing Settings")]

    public Transform leftLeg;

    public Transform rightLeg;

    public float legSwingSpeed = 10f;

    public float legSwingAngle = 35f;



    [Header("Ladder Settings")]

    public float climbSpeed = 5f;

    public string ladderTag = "Ladder";



    private CharacterController controller;

    private Rigidbody rb;

    private Vector3 velocity;

    private bool isClimbing = false;

    private Transform currentLadder;

    private float swingTimer = 0f;

    private float coyoteTimeCounter = 0f;

    private float jumpBufferCounter = 0f;



    void Start()

    {

        controller = GetComponent<CharacterController>();

        rb = GetComponent<Rigidbody>();

    }



    void Update()

    {

        float horizontal = Input.GetAxisRaw("Horizontal");

        float vertical = Input.GetAxisRaw("Vertical");



        if (isClimbing && currentLadder != null)

        {

            HandleLadderClimb(horizontal, vertical);

        }

        else

        {

            HandleNormalMovement(horizontal, vertical);

        }

    }



    private void HandleLadderClimb(float horizontal, float vertical)

    {

        Vector3 climbMove = (currentLadder.up * vertical * climbSpeed) + (transform.right * horizontal * (climbSpeed * 0.5f));

        bool isMoving = Mathf.Abs(vertical) > 0.1f || Mathf.Abs(horizontal) > 0.1f;



        SwingLegs(isMoving);



        if (controller != null)

        {

            velocity.y = 0f;

            controller.Move(climbMove * Time.deltaTime);

        }

        else if (rb != null)

        {

            rb.useGravity = false;

            rb.linearVelocity = climbMove;

        }

    }



    private void HandleNormalMovement(float horizontal, float vertical)

    {

        Vector3 inputDir = new Vector3(horizontal, 0f, vertical).normalized;

        bool isMoving = inputDir.magnitude >= 0.1f;

        Vector3 moveDir = Vector3.zero;



        if (isMoving)

        {

            float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg;

            if (Camera.main != null)

            {

                targetAngle += Camera.main.transform.eulerAngles.y;

            }



            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);



            moveDir = (Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward).normalized;

        }



        SwingLegs(isMoving);



        if (controller != null)

        {

            // Track grounded state with coyote time so uneven platforms don't eat your jump

            if (controller.isGrounded)

            {

                coyoteTimeCounter = coyoteTime;

                if (velocity.y < 0f)

                {

                    velocity.y = -2f;

                }

            }

            else

            {

                coyoteTimeCounter -= Time.deltaTime;

            }



            // Buffer jump presses slightly before landing so jumping feels responsive

            if (Input.GetButtonDown("Jump"))

            {

                jumpBufferCounter = jumpBufferTime;

            }

            else

            {

                jumpBufferCounter -= Time.deltaTime;

            }



            if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)

            {

                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

                jumpBufferCounter = 0f;

                coyoteTimeCounter = 0f;

            }



            velocity.y += gravity * Time.deltaTime;



            // Combine player movement, gravity/jump, and TowerWindZone push into ONE Move() call

            Vector3 horizontalWind = new Vector3(TowerWindZone.CurrentWindVelocity.x, 0f, TowerWindZone.CurrentWindVelocity.z);

            Vector3 finalMove = (moveDir * moveSpeed) + horizontalWind + velocity;

            controller.Move(finalMove * Time.deltaTime);

        }

        else if (rb != null)

        {

            rb.useGravity = true;

            rb.linearVelocity = new Vector3(moveDir.x * moveSpeed, rb.linearVelocity.y, moveDir.z * moveSpeed);



            if (Input.GetButtonDown("Jump") && Mathf.Abs(rb.linearVelocity.y) < 0.05f)

            {

                rb.AddForce(Vector3.up * Mathf.Sqrt(jumpHeight * -2f * gravity), ForceMode.VelocityChange);

            }

        }

    }



    private void SwingLegs(bool isMoving)

    {

        if (leftLeg == null || rightLeg == null) return;



        if (isMoving)

        {

            swingTimer += Time.deltaTime * legSwingSpeed;

            float angle = Mathf.Sin(swingTimer) * legSwingAngle;



            leftLeg.localRotation = Quaternion.Euler(angle, 0f, 0f);

            rightLeg.localRotation = Quaternion.Euler(-angle, 0f, 0f);

        }

        else

        {

            swingTimer = 0f;

            leftLeg.localRotation = Quaternion.Lerp(leftLeg.localRotation, Quaternion.identity, Time.deltaTime * 10f);

            rightLeg.localRotation = Quaternion.Lerp(rightLeg.localRotation, Quaternion.identity, Time.deltaTime * 10f);

        }

    }



    private void OnTriggerEnter(Collider other)

    {

        if (other.CompareTag(ladderTag))

        {

            isClimbing = true;

            currentLadder = other.transform;

            velocity.y = 0f;

        }

    }



    private void OnTriggerExit(Collider other)

    {

        if (other.CompareTag(ladderTag))

        {

            isClimbing = false;

            currentLadder = null;

            if (rb != null)

            {

                rb.useGravity = true;

            }

        }

    }

}