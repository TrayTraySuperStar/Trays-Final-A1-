using NUnit.Framework;
using UnityEngine;

public class Jumpad : MonoBehaviour
{
    [Header("Jump Pad Settings")]
    public float launchSpeed = 650f;
    public float launchDuration = 0.8f;

    private CharacterController activePlayer;
    private float boostTimer = 0f;
    private BoxCollider boxCol;

    void Start()
    {
        boxCol = GetComponent<BoxCollider>();
    }

    void FixedUpdate()
    {
        if (boxCol != null && boostTimer <= 0f)
        {
            Vector3 center = boxCol.bounds.center + Vector3.up * (boxCol.bounds.extents.y + 2.5f);
            Vector3 halfExtents = new Vector3(boxCol.bounds.extents.x, 3f, boxCol.bounds.extents.z);
            Collider[] hits = Physics.OverlapBox(center, halfExtents, transform.rotation);

            foreach (Collider hit in hits)
            {
                CharacterController cc = hit.GetComponent<CharacterController>();
                if (cc != null)
                {
                    activePlayer = cc;
                    boostTimer = launchDuration;
                    break;
                }
            }
        }
    }

    void Update()
    {
        if (boostTimer > 0f && activePlayer != null)
        {
            boostTimer -= Time.deltaTime;
            float currentSpeed = Mathf.Lerp(0f, launchSpeed, boostTimer / launchDuration);
            activePlayer.Move(Vector3.up * currentSpeed * Time.deltaTime);
        }
    }
}
