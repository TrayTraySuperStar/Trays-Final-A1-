using System.Collections;

using UnityEngine;



public class PlayerAttack : MonoBehaviour

{

    [Header("Sword Equip & Hotbar")]

    public GameObject swordVisual;

    public Texture2D swordIcon; // Optional: drag any sword image here

    public KeyCode toggleKey = KeyCode.Alpha1;



    [Header("Sword Swing Animation")]

    public Transform swordObject;

    public float swingAngle = 90f;

    public float swingSpeed = 14f;

    public float attackCooldown = 0.45f;



    [Header("Zombie Damage Settings")]

    public float swordDamage = 25f;

    public float attackRange = 65f;

    public AudioSource slashSound;



    private bool isEquipped = true;

    private bool hasSwordUnlocked = true;

    private bool isSwinging = false;

    private float nextAttackTime = 0f;

    private Quaternion swordStartRot;

    private CharacterController playerCC;

    private Rect hotbarRect;



    void Start()

    {

        playerCC = GetComponent<CharacterController>();

        if (swordObject != null) swordStartRot = swordObject.localRotation;

        if (swordVisual != null) swordVisual.SetActive(isEquipped && hasSwordUnlocked);

    }



    void Update()

    {

        if (Time.timeScale == 0f || !hasSwordUnlocked) return;



        if (Input.GetKeyDown(toggleKey) && !isSwinging)

        {

            ToggleSword();

        }



        Vector2 guiMousePos = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);

        bool clickingHotbar = hotbarRect.Contains(guiMousePos);



        if (isEquipped && !clickingHotbar && Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime && !isSwinging)

        {

            nextAttackTime = Time.time + attackCooldown;

            StartCoroutine(SwingAndHit());

        }

    }



    void ToggleSword()

    {

        if (isSwinging || !hasSwordUnlocked) return;

        isEquipped = !isEquipped;

        if (swordVisual != null) swordVisual.SetActive(isEquipped);

    }



    // Call this when the zombie gate is cleared to remove the sword & hotbar icon

    public void RemoveSwordAfterZombies()

    {

        hasSwordUnlocked = false;

        isEquipped = false;

        if (swordVisual != null) swordVisual.SetActive(false);

    }



    void OnGUI()

    {

        if (Time.timeScale == 0f || !hasSwordUnlocked) return;



        // Scales nicely for 4K UHD (3840x2160) and 1080p screens alike

        float size = Mathf.Round(Screen.height * 0.11f);

        float margin = Mathf.Round(Screen.height * 0.03f);

        hotbarRect = new Rect((Screen.width - size) / 2f, Screen.height - size - margin, size, size);



        GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);

        buttonStyle.fontSize = Mathf.RoundToInt(size * 0.17f);

        buttonStyle.fontStyle = FontStyle.Bold;

        buttonStyle.normal.textColor = Color.white;



        GUI.backgroundColor = isEquipped ? new Color(1f, 0.85f, 0.2f, 1f) : new Color(0.2f, 0.2f, 0.2f, 0.85f);



        GUIContent content = swordIcon != null

        ? new GUIContent(swordIcon)

        : new GUIContent(isEquipped ? "[1]\nSWORD\n(ON)" : "[1]\nSWORD\n(OFF)");



        if (GUI.Button(hotbarRect, content, buttonStyle))

        {

            ToggleSword();

        }

    }



    IEnumerator SwingAndHit()

    {

        isSwinging = true;

        if (slashSound != null) slashSound.Play();

        HitZombiesInRange();



        if (swordObject != null)

        {

            Quaternion targetRot = swordStartRot * Quaternion.Euler(swingAngle, 0f, 0f);

            float t = 0f;

            while (t < 1f)

            {

                t += Time.deltaTime * swingSpeed;

                swordObject.localRotation = Quaternion.Slerp(swordStartRot, targetRot, t);

                yield return null;

            }



            t = 0f;

            while (t < 1f)

            {

                t += Time.deltaTime * swingSpeed;

                swordObject.localRotation = Quaternion.Slerp(targetRot, swordStartRot, t);

                yield return null;

            }

            swordObject.localRotation = swordStartRot;

        }



        isSwinging = false;

    }



    void HitZombiesInRange()

    {

        Vector3 attackOrigin = swordObject != null ? swordObject.position : (playerCC != null ? playerCC.bounds.center : transform.position);

        ZombieHealth[] allZombies = FindObjectsByType<ZombieHealth>(FindObjectsSortMode.None);



        foreach (ZombieHealth zombie in allZombies)

        {

            if (zombie == null || !zombie.gameObject.activeInHierarchy) continue;



            Vector3 closestPoint = zombie.transform.position;

            float closestDist = Vector3.Distance(attackOrigin, closestPoint);



            foreach (Renderer r in zombie.GetComponentsInChildren<Renderer>())

            {

                Vector3 pt = r.bounds.ClosestPoint(attackOrigin);

                float d = Vector3.Distance(attackOrigin, pt);

                if (d < closestDist)

                {

                    closestDist = d;

                    closestPoint = pt;

                }

            }



            if (closestDist <= attackRange)

            {

                Vector3 flatDir = closestPoint - attackOrigin;

                flatDir.y = 0f;

                Vector3 flatForward = transform.forward;

                flatForward.y = 0f;



                if (flatDir.sqrMagnitude > 0.01f && Vector3.Dot(flatForward.normalized, flatDir.normalized) < 0f)

                    continue;



                bool wasAlive = zombie.gameObject.activeInHierarchy;

                zombie.SendMessage("TakeDamage", swordDamage, SendMessageOptions.DontRequireReceiver);

                zombie.SendMessage("TakeDamage", Mathf.RoundToInt(swordDamage), SendMessageOptions.DontRequireReceiver);



                if (wasAlive && (zombie == null || !zombie.gameObject.activeInHierarchy) && ZombiePointGate.Instance != null)

                {

                    ZombiePointGate.Instance.AddZombiePoints();

                }

            }

        }

    }

}