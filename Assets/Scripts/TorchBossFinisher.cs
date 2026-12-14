using UnityEngine;

using System.Collections;



public class TorchBossFinisher : MonoBehaviour

{

    public Transform player, playerRightHand, bossGhost;

    public GameObject playerSword, gameOverScreen;

    public Light torchSpotLight;

    public Camera mainCamera;

    public Vector3 handOffset = new Vector3(2.2f, 1.4f, 2.0f), handRotation = new Vector3(90f, 0f, 0f);

    public float torchHandScale = 0.03f, pickupDistance = 35f, bossEncounterDistance = 300f;

    public AudioClip pickupSound, blastSound, jumpScareSound;



    private bool hasTorch, encounterStarted, bossDefeated, playerDead;

    private string warningMessage = "";

    private float warningTimer, origRange, origIntensity, origAngle;

    private GUIStyle boxStyle, textStyle, buttonStyle, warningStyle;



    private void Start()

    {

        if (mainCamera == null) mainCamera = Camera.main;

        if (torchSpotLight == null) torchSpotLight = GetComponentInChildren<Light>();

        if (torchSpotLight != null) { origRange = torchSpotLight.range; origIntensity = torchSpotLight.intensity; origAngle = torchSpotLight.spotAngle; torchSpotLight.enabled = false; }

    }



    private void Update()

    {

        if (player == null) return;

        if (warningTimer > 0f) warningTimer -= Time.unscaledDeltaTime;

        if (hasTorch && playerSword != null && playerSword.activeSelf) playerSword.SetActive(false);

        if (gameOverScreen != null && gameOverScreen.activeInHierarchy && !playerDead) { playerDead = true; StopAudio(); }



        if (!hasTorch) { if (Vector3.Distance(player.position, transform.position) <= pickupDistance) EquipTorch(); return; }

        if (!encounterStarted && !bossDefeated && !playerDead && bossGhost != null && Vector3.Distance(player.position, bossGhost.position) <= bossEncounterDistance) TriggerPrompt();

    }



    private void EquipTorch()

    {

        hasTorch = true;

        if (pickupSound != null) AudioSource.PlayClipAtPoint(pickupSound, player.position, 1f);

        if (playerSword != null) playerSword.SetActive(false);

        foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = false;

        if (TryGetComponent<Rigidbody>(out var rb)) rb.isKinematic = true;



        Transform target = playerRightHand != null ? playerRightHand : player;

        transform.SetParent(target, false);

        transform.localPosition = handOffset;

        transform.localRotation = Quaternion.Euler(handRotation);

        transform.localScale = Vector3.one * torchHandScale;



        if (torchSpotLight != null) torchSpotLight.enabled = true;

        ShowMsg("Flashlight equipped!");

    }



    private void TriggerPrompt() { encounterStarted = true; SetMove(false); Cursor.lockState = CursorLockMode.None; Cursor.visible = true; Vector3 d = bossGhost.position - player.position; d.y = 0f; if (d.sqrMagnitude > 0.01f) player.rotation = Quaternion.LookRotation(d); }

    private void ShowMsg(string m) { warningMessage = m; warningTimer = 2.5f; }

    private void SetMove(bool s) { if (player != null && player.GetComponent("PlayerMovement") is MonoBehaviour pm) pm.enabled = s; if (bossGhost != null && bossGhost.GetComponent("GhostPatrol") is MonoBehaviour gp) gp.enabled = s; }

    private void StopAudio() { foreach (AudioSource a in FindObjectsByType<AudioSource>(FindObjectsSortMode.None)) if (a != null && !a.gameObject.name.ToLower().Contains("game over")) a.Stop(); }



    private void OnGUI()

    {

        if (playerDead || (gameOverScreen != null && gameOverScreen.activeInHierarchy)) return;

        if (boxStyle == null)

        {

            int fs = Mathf.Max(16, Mathf.RoundToInt(Screen.height * 0.028f));

            boxStyle = new GUIStyle(GUI.skin.box); Texture2D tex = new Texture2D(1, 1); tex.SetPixel(0, 0, new Color(0.08f, 0.10f, 0.15f, 0.94f)); tex.Apply(); boxStyle.normal.background = tex;

            textStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = fs, wordWrap = true }; textStyle.normal.textColor = Color.white;

            buttonStyle = new GUIStyle(GUI.skin.button) { fontStyle = FontStyle.Bold, fontSize = fs }; buttonStyle.normal.textColor = Color.white;

            warningStyle = new GUIStyle(textStyle); warningStyle.normal.textColor = new Color(1f, 0.85f, 0.2f);

        }

        float w = Screen.width, h = Screen.height;

        if (hasTorch && !bossDefeated)

        {

            Rect slot = new Rect(w * 0.03f, h * 0.80f, w * 0.14f, h * 0.14f); GUI.Box(slot, "", boxStyle);

            if (GUI.Button(new Rect(slot.x + 8, slot.y + 8, slot.width - 16, slot.height - 16), "TORCH\n(Click)", buttonStyle))

            {

                if (!encounterStarted && bossGhost != null && Vector3.Distance(player.position, bossGhost.position) <= bossEncounterDistance * 1.25f) TriggerPrompt();

                else if (!encounterStarted) ShowMsg("You cannot use this at this time!");

            }

        }

        if (warningTimer > 0f) { Rect wr = new Rect(w * 0.25f, h * 0.12f, w * 0.50f, h * 0.09f); GUI.Box(wr, "", boxStyle); GUI.Label(wr, warningMessage, warningStyle); }

        if (encounterStarted && !bossDefeated)

        {

            Rect dr = new Rect(w * 0.20f, h * 0.62f, w * 0.60f, h * 0.28f); GUI.Box(dr, "", boxStyle);

            GUI.Label(new Rect(dr.x + 20, dr.y + 15, dr.width - 40, dr.height * 0.50f), "It looks like the King Boss is blocking the path.\nWould you like to use the flashlight?", textStyle);

            float bw = dr.width * 0.32f, bh = dr.height * 0.30f, by = dr.y + dr.height * 0.58f;

            GUI.backgroundColor = new Color(0.15f, 0.75f, 0.25f); if (GUI.Button(new Rect(dr.x + dr.width * 0.12f, by, bw, bh), "YES", buttonStyle)) { encounterStarted = false; StartCoroutine(KillBoss()); }

            GUI.backgroundColor = new Color(0.85f, 0.15f, 0.15f); if (GUI.Button(new Rect(dr.x + dr.width * 0.56f, by, bw, bh), "NO", buttonStyle)) { encounterStarted = false; StartCoroutine(BossKillsPlayer()); }

            GUI.backgroundColor = Color.white;

        }

    }



    private IEnumerator KillBoss()

    {

        Transform cam = mainCamera.transform, p = cam.parent; Vector3 op = cam.localPosition; Quaternion or = cam.localRotation; cam.SetParent(null);

        if (blastSound != null) AudioSource.PlayClipAtPoint(blastSound, player.position, 1f);

        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.8f) { cam.position = Vector3.Lerp(cam.position, player.position + player.forward * 75f + player.right * 35f + Vector3.up * 45f, Time.deltaTime * 6f); cam.LookAt(player.position + Vector3.up * 35f); yield return null; }

        if (torchSpotLight != null) { torchSpotLight.color = new Color(1f, 0.96f, 0.75f); torchSpotLight.range = bossEncounterDistance * 3f; torchSpotLight.spotAngle = 115f; torchSpotLight.intensity = origIntensity * 25f; }

        GameObject burst = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(burst.GetComponent<Collider>()); burst.GetComponent<Renderer>().material.color = new Color(1f, 0.95f, 0.6f, 0.85f);

        Vector3 bs = bossGhost.localScale, bp = bossGhost.position;

        for (float t = 0f; t < 1f; t += Time.deltaTime / 1.5f) { cam.position = player.position - player.forward * 90f + player.right * 45f + Vector3.up * 55f + Random.insideUnitSphere * (6f * (1f - t)); cam.LookAt(bossGhost.position + Vector3.up * 20f); burst.transform.localScale = Vector3.one * Mathf.Lerp(10f, 190f, t); burst.transform.position = Vector3.Lerp(transform.position, bossGhost.position, t * 0.6f); bossGhost.position = bp + Random.insideUnitSphere * 8f; bossGhost.Rotate(0f, 720f * Time.deltaTime, 0f); bossGhost.localScale = Vector3.Lerp(bs, Vector3.zero, t * t); yield return null; }

        Destroy(burst); Destroy(bossGhost.gameObject); bossDefeated = true;

        if (torchSpotLight != null) { torchSpotLight.range = origRange; torchSpotLight.spotAngle = origAngle; torchSpotLight.intensity = origIntensity; }

        if (p != null) { cam.SetParent(p); cam.localPosition = op; cam.localRotation = or; }

        SetMove(true); ShowMsg("King Boss Defeated! Grab the LEGO Brick!");

    }



    private IEnumerator BossKillsPlayer()

    {

        playerDead = true; Transform cam = mainCamera.transform; cam.SetParent(null);

        if (jumpScareSound != null) AudioSource.PlayClipAtPoint(jumpScareSound, bossGhost.position, 1f);

        if (torchSpotLight != null) torchSpotLight.enabled = false;

        Vector3 gs = bossGhost.position, gt = player.position + Vector3.up * 15f, gsc = bossGhost.localScale;

        for (float t = 0f; t < 1f; t += Time.deltaTime / 1.1f) { cam.position = player.position - player.forward * 65f + Vector3.up * 45f + Random.insideUnitSphere * 5f; cam.LookAt(bossGhost.position + Vector3.up * 20f); bossGhost.position = Vector3.Lerp(gs, gt, t * t); bossGhost.localScale = Vector3.Lerp(gsc, gsc * 1.45f, t); yield return null; }

        player.Rotate(90f, 0f, 0f); yield return new WaitForSeconds(0.5f); StopAudio(); if (gameOverScreen != null) gameOverScreen.SetActive(true);

    }

}