using UnityEngine;

using TMPro;

using System.Collections;



public class CarStageGate : MonoBehaviour

{

    public Transform player;

    public Transform carSectionEndPoint;

    public TMP_Text barrierText;

    public float finishTriggerDistance = 300f;

    public float fadeOutDuration = 1.5f;



    private bool unlocked = false;

    private Collider barrierCollider;

    private Renderer barrierRenderer;



    private void Start()

    {

        barrierCollider = GetComponent<Collider>();

        barrierRenderer = GetComponent<Renderer>();

        if (barrierText != null) barrierText.text = "Pass car section to go on to the next zone";

    }



    private void Update()

    {

        if (unlocked || player == null) return;



        // Check horizontal (X/Z) distance to CarFinishPoint OR to the barrier itself (ignores Y height offset!)

        Transform target = carSectionEndPoint != null ? carSectionEndPoint : transform;

        Vector2 p2D = new Vector2(player.position.x, player.position.z);

        Vector2 t2D = new Vector2(target.position.x, target.position.z);



        if (Vector2.Distance(p2D, t2D) <= finishTriggerDistance)

        {

            UnlockCarBarrier();

        }

    }



    // Backup: Also unlocks immediately if Player physically touches the barrier at the end of the road!

    private void OnCollisionEnter(Collision col)

    {

        if (!unlocked && player != null && col.transform.root == player.root)

            UnlockCarBarrier();

    }



    private void OnTriggerEnter(Collider other)

    {

        if (!unlocked && player != null && other.transform.root == player.root)

            UnlockCarBarrier();

    }



    private void UnlockCarBarrier()

    {

        unlocked = true;

        StartCoroutine(FadeOutBarrier());

    }



    private IEnumerator FadeOutBarrier()

    {

        if (barrierCollider != null) barrierCollider.enabled = false;

        if (barrierText != null) barrierText.text = "CAR TRIAL COMPLETE! NEXT ZONE UNLOCKED!";



        Color startColor = Color.red;

        if (barrierRenderer != null)

        {

            // Force URP Lit material to Transparent mode via code so it visibly fades!

            Material mat = barrierRenderer.material;

            mat.SetFloat("_Surface", 1f);

            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);

            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);

            mat.SetInt("_ZWrite", 0);

            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");

            mat.renderQueue = 3000;

            startColor = mat.color;

        }



        Color textStart = barrierText != null ? barrierText.color : Color.white;



        for (float t = 0f; t < 1f; t += Time.deltaTime / fadeOutDuration)

        {

            float alpha = Mathf.Lerp(1f, 0f, t);

            if (barrierRenderer != null)

            {

                Color c = startColor; c.a = alpha;

                barrierRenderer.material.color = c;

            }

            if (barrierText != null)

            {

                Color tc = textStart; tc.a = alpha;

                barrierText.color = tc;

            }

            yield return null;

        }



        if (barrierText != null) barrierText.gameObject.SetActive(false);

        gameObject.SetActive(false);

    }

}