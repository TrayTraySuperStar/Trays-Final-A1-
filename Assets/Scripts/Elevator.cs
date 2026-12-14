using NUnit.Framework;
using UnityEngine;

public class Elevator : MonoBehaviour
{
    [Header("Elevator Settings")]
    public float liftHeight = 350f;
    public float liftSpeed = 120f;
    public float waitAtTop = 2.0f;

    private Vector3 startPos;
    private Vector3 topPos;
    private bool goingUp = false;
    private bool goingDown = false;
    private float waitTimer = 0f;

    private CharacterController rider;
    private Vector3 lastPosition;
    private BoxCollider boxCol;

    void Start()
    {
        startPos = transform.position;
        topPos = startPos + Vector3.up * liftHeight;
        lastPosition = transform.position;
        boxCol = GetComponent<BoxCollider>();
    }

    void FixedUpdate()
    {
        // Check right above the top of the platform without needing a second collider
        if (boxCol != null)
        {
            Vector3 center = boxCol.bounds.center + Vector3.up * (boxCol.bounds.extents.y + 2.5f);
            Vector3 halfExtents = new Vector3(boxCol.bounds.extents.x, 3f, boxCol.bounds.extents.z);
            Collider[] hits = Physics.OverlapBox(center, halfExtents, transform.rotation);

            CharacterController foundPlayer = null;
            foreach (Collider hit in hits)
            {
                CharacterController cc = hit.GetComponent<CharacterController>();
                if (cc != null)
                {
                    foundPlayer = cc;
                    break;
                }
            }

            if (foundPlayer != null)
            {
                rider = foundPlayer;
                rider.transform.SetParent(transform);
                if (!goingUp && !goingDown && waitTimer <= 0f)
                {
                    goingUp = true;
                }
            }
            else if (rider != null)
            {
                rider.transform.SetParent(null);
                rider = null;
            }
        }

        // Move elevator
        if (goingUp)
        {
            transform.position = Vector3.MoveTowards(transform.position, topPos, liftSpeed * Time.fixedDeltaTime);
            if (Vector3.Distance(transform.position, topPos) < 0.05f)
            {
                transform.position = topPos;
                goingUp = false;
                waitTimer = waitAtTop;
            }
        }
        else if (waitTimer > 0f)
        {
            waitTimer -= Time.fixedDeltaTime;
            if (waitTimer <= 0f)
            {
                goingDown = true;
            }
        }
        else if (goingDown)
        {
            transform.position = Vector3.MoveTowards(transform.position, startPos, liftSpeed * Time.fixedDeltaTime);
            if (Vector3.Distance(transform.position, startPos) < 0.05f)
            {
                transform.position = startPos;
                goingDown = false;
            }
        }

        Vector3 deltaMove = transform.position - lastPosition;
        if (rider != null && deltaMove != Vector3.zero)
        {
            rider.Move(deltaMove);
        }

        lastPosition = transform.position;
    }
}
