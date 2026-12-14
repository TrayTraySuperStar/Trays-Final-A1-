using UnityEngine;



public class EnemyFollowAttack : MonoBehaviour

{

    public Transform player;

    public Transform leftFoot;

    public Transform rightFoot;



    [Header("Movement & Combat")]

    public float moveSpeed = 30f;

    public float chaseRange = 500f;

    public float attackRange = 35f;

    public int damage = 20;

    public float attackCooldown = 1.5f;

    public float facingOffset = 0f;



    [Header("Foot Walk Swing")]

    public float walkSwingSpeed = 10f;

    public float walkSwingDistance = 1.5f;



    [Header("Barrier & Tree Blocking")]

    public float obstacleCheckDistance = 6f;

    public float maxHeightDifference = 30f; // Stops zombies entering Car/Ghost sections



    private float nextAttackTime = 0f;

    private PlayerHealth playerHealth;

    private Vector3 bodyOffset;

    private Vector3 leftFootStartLocalPos;

    private Vector3 rightFootStartLocalPos;

    private float spawnY;



    void Start()

    {

        spawnY = transform.position.y;

        playerHealth = FindAnyObjectByType<PlayerHealth>();

        if (playerHealth != null)

            player = playerHealth.transform;



        Renderer[] rends = GetComponentsInChildren<Renderer>();

        if (rends.Length > 0)

        {

            Bounds b = rends[0].bounds;

            for (int i = 1; i < rends.Length; i++)

                b.Encapsulate(rends[i].bounds);



            bodyOffset = b.center - transform.position;

        }



        if (leftFoot != null) leftFootStartLocalPos = leftFoot.localPosition;

        if (rightFoot != null) rightFootStartLocalPos = rightFoot.localPosition;

    }



    void Update()

    {

        if (player == null) return;



        // If player goes up into the Car or Ghost section, zombies stop chasing

        if (Mathf.Abs(player.position.y - spawnY) > maxHeightDifference)

        {

            ResetFeet();

            return;

        }



        Vector3 currentBodyPos = transform.position + bodyOffset;

        Vector3 toPlayer = player.position - currentBodyPos;

        toPlayer.y = 0f;



        if (toPlayer.sqrMagnitude > 0.01f)

        {

            float targetYaw = Quaternion.LookRotation(toPlayer).eulerAngles.y + facingOffset;

            float turnStep = Mathf.DeltaAngle(transform.eulerAngles.y, targetYaw);



            transform.RotateAround(currentBodyPos, Vector3.up, turnStep);

            bodyOffset = currentBodyPos - transform.position;

        }



        float distance = toPlayer.magnitude;



        if (distance <= chaseRange && distance > attackRange)

        {

            Vector3 desiredDir = toPlayer.normalized;

            Vector3 moveDir = GetUnblockedDirection(desiredDir);



            // Only step forward if not blocked by a tree, wall, or barrier

            if (moveDir != Vector3.zero)

            {

                transform.position += moveDir * moveSpeed * Time.deltaTime;

            }



            float stride = Mathf.Sin(Time.time * walkSwingSpeed) * walkSwingDistance;

            if (leftFoot != null)

                leftFoot.localPosition = leftFootStartLocalPos + new Vector3(0f, 0f, stride);

            if (rightFoot != null)

                rightFoot.localPosition = rightFootStartLocalPos + new Vector3(0f, 0f, -stride);

        }

        else

        {

            ResetFeet();



            if (distance <= attackRange && Time.time >= nextAttackTime)

            {

                nextAttackTime = Time.time + attackCooldown;

                if (playerHealth != null)

                    playerHealth.TakeDamage(damage);

            }

        }

    }



    Vector3 GetUnblockedDirection(Vector3 forwardDir)

    {

        if (!HitsTreeOrBarrier(forwardDir))

            return forwardDir;



        // Steer around trees/barriers if blocked straight ahead

        Vector3 leftDir = Quaternion.Euler(0f, -65f, 0f) * forwardDir;

        if (!HitsTreeOrBarrier(leftDir)) return leftDir.normalized;



        Vector3 rightDir = Quaternion.Euler(0f, 65f, 0f) * forwardDir;

        if (!HitsTreeOrBarrier(rightDir)) return rightDir.normalized;



        return Vector3.zero; // Stop cleanly at the barrier instead of walking through it!

    }



    bool HitsTreeOrBarrier(Vector3 dir)

    {

        // Cast from slightly above ground (Y + 3) so giant sky/zone boxes don't freeze zombies

        Vector3 origin = new Vector3((transform.position + bodyOffset).x, transform.position.y + 3f, (transform.position + bodyOffset).z);

        RaycastHit[] hits = Physics.RaycastAll(origin, dir, obstacleCheckDistance, ~0, QueryTriggerInteraction.Ignore);



        foreach (RaycastHit hit in hits)

        {

            if (hit.transform.IsChildOf(transform) || hit.transform == transform) continue;

            if (hit.transform.IsChildOf(player) || hit.transform == player) continue;

            if (hit.collider.GetComponentInParent<EnemyFollowAttack>() != null) continue;



            string objName = hit.collider.gameObject.name.ToLower();

            // Block on trees, walls, barriers, and buildings (ignores huge zone cubes)

            if (objName.Contains("tree") || objName.Contains("wall") || objName.Contains("barrier") ||

 objName.Contains("brick") || objName.Contains("cube") || objName.Contains("building"))

            {

                // Ignore the giant 788-wide zone cube so zombies inside it don't freeze

                if (hit.collider.bounds.size.x > 300f && hit.collider.bounds.size.z > 300f) continue;

                return true;

            }

        }

        return false;

    }



    void ResetFeet()

    {

        if (leftFoot != null)

            leftFoot.localPosition = Vector3.Lerp(leftFoot.localPosition, leftFootStartLocalPos, Time.deltaTime * 10f);

        if (rightFoot != null)

            rightFoot.localPosition = Vector3.Lerp(rightFoot.localPosition, rightFootStartLocalPos, Time.deltaTime * 10f);

    }

}