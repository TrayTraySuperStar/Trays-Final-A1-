using NUnit.Framework;
using UnityEngine;

public class Ladder : MonoBehaviour
{
    [Header("Climb Settings")]
    public float climbSpeed = 180f;

    [Header("Player Arms (Drag from Player Hierarchy)")]
    public Transform leftArm;
    public Transform rightArm;
    public float armReachSpeed = 12f;
    public float armSwingAmount = 35f;

    private CharacterController activePlayer;
    private MonoBehaviour playerMovementScript;
    private Animator playerAnimator;
    private bool isClimbing = false;

    private Quaternion leftArmStartRot;
    private Quaternion rightArmStartRot;

    private void OnTriggerStay(Collider other)
    {
        CharacterController cc = other.GetComponent<CharacterController>();
        if (cc != null)
        {
            activePlayer = cc;
            if (playerAnimator == null) playerAnimator = other.GetComponentInChildren<Animator>();

            if (playerMovementScript == null)
            {
                foreach (var script in other.GetComponents<MonoBehaviour>())
                {
                    if (script.GetType().Name.Contains("Movement"))
                    {
                        playerMovementScript = script;
                        break;
                    }
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        CharacterController cc = other.GetComponent<CharacterController>();
        if (cc != null && cc == activePlayer)
        {
            StopClimbing();
            activePlayer = null;
        }
    }

    void Update()
    {
        if (activePlayer == null) return;

        float vertical = Input.GetAxisRaw("Vertical");
        float horizontal = Input.GetAxisRaw("Horizontal");

        if (Mathf.Abs(vertical) > 0.01f)
        {
            if (!isClimbing) StartClimbing();

            Vector3 climbMove = (Vector3.up * vertical + transform.right * horizontal * 0.5f) * climbSpeed * Time.deltaTime;
            activePlayer.Move(climbMove);

            // Alternate left and right arms reaching up for the ladder rungs
            float swing = Mathf.Sin(Time.time * armReachSpeed) * armSwingAmount;
            if (leftArm != null)
                leftArm.localRotation = Quaternion.Euler(-130f + swing, 0f, 0f);
            if (rightArm != null)
                rightArm.localRotation = Quaternion.Euler(-130f - swing, 0f, 0f);
        }

        if (isClimbing && Input.GetKeyDown(KeyCode.Space))
        {
            StopClimbing();
            activePlayer = null;
        }
    }

    void StartClimbing()
    {
        isClimbing = true;
        if (leftArm != null) leftArmStartRot = leftArm.localRotation;
        if (rightArm != null) rightArmStartRot = rightArm.localRotation;

        if (playerMovementScript != null) playerMovementScript.enabled = false;
        if (playerAnimator != null) playerAnimator.enabled = false; // Pause Animator so it doesn't override the arms
    }

    void StopClimbing()
    {
        isClimbing = false;
        if (leftArm != null) leftArm.localRotation = leftArmStartRot;
        if (rightArm != null) rightArm.localRotation = rightArmStartRot;

        if (playerMovementScript != null) playerMovementScript.enabled = true;
        if (playerAnimator != null) playerAnimator.enabled = true;
    }
}
