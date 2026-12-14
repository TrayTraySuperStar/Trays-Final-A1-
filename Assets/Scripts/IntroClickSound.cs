using UnityEngine;



public class IntroClickSound : MonoBehaviour

{

    public AudioClip clickSound;

    public float delayBeforeClick = 25.0f;



    private float timer = 0f;

    private bool hasPlayed = false;



    void Update()

    {

        timer += Time.deltaTime;



        if (timer >= delayBeforeClick && !hasPlayed && (Input.GetMouseButtonDown(0) || Input.anyKeyDown))

        {

            hasPlayed = true;

            if (clickSound != null)

            {

                Vector3 pos = Camera.main != null ? Camera.main.transform.position : Vector3.zero;

                AudioSource.PlayClipAtPoint(clickSound, pos, 1f);

            }

        }

    }

}