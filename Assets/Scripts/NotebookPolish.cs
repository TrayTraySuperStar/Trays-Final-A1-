using UnityEngine;

using UnityEngine.UI;

using UnityEngine.EventSystems;

using System.Collections;



public class NotebookPolish : MonoBehaviour

{

    [Header("Notebook Flash Effect")]

    public RectTransform notebookRect;

    public Color flashColor = new Color(1f, 0.92f, 0.55f, 0.35f);

    public float flashSpeed = 3.0f;



    [Header("Menu Buttons")]

    public Button[] menuButtons;

    public float hoverScale = 1.12f;



    private Image flashOverlay;



    private void Start()

    {

        if (notebookRect == null) notebookRect = GetComponent<RectTransform>();



        GameObject overlayObj = new GameObject("PageFlashOverlay", typeof(RectTransform), typeof(Image));

        overlayObj.transform.SetParent(notebookRect, false);

        overlayObj.transform.SetAsFirstSibling();



        RectTransform rt = overlayObj.GetComponent<RectTransform>();

        rt.anchorMin = Vector2.zero;

        rt.anchorMax = Vector2.one;

        rt.offsetMin = Vector2.zero;

        rt.offsetMax = Vector2.zero;



        flashOverlay = overlayObj.GetComponent<Image>();

        flashOverlay.color = new Color(flashColor.r, flashColor.g, flashColor.b, 0f);

        flashOverlay.raycastTarget = false;



        foreach (Button btn in menuButtons)

        {

            if (btn == null) continue;

            AddHoverEffect(btn.gameObject);

        }

    }



    private void Update()

    {

        if (flashOverlay != null)

        {

            float pulse = (Mathf.Sin(Time.time * flashSpeed) + 1f) * 0.5f;

            flashOverlay.color = new Color(flashColor.r, flashColor.g, flashColor.b, pulse * flashColor.a);

        }

    }



    private void AddHoverEffect(GameObject buttonObj)

    {

        EventTrigger trigger = buttonObj.GetComponent<EventTrigger>();

        if (trigger == null) trigger = buttonObj.AddComponent<EventTrigger>();



        EventTrigger.Entry enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };

        enter.callback.AddListener((data) => { StartCoroutine(AnimateButton(buttonObj.transform, Vector3.one * hoverScale, -3f)); });

        trigger.triggers.Add(enter);



        EventTrigger.Entry exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };

        exit.callback.AddListener((data) => { StartCoroutine(AnimateButton(buttonObj.transform, Vector3.one, 0f)); });

        trigger.triggers.Add(exit);

    }



    private IEnumerator AnimateButton(Transform target, Vector3 endScale, float endZRot)

    {

        Quaternion endRot = Quaternion.Euler(0f, 0f, endZRot);

        float t = 0f;

        Vector3 startScale = target.localScale;

        Quaternion startRot = target.localRotation;



        while (t < 1f)

        {

            t += Time.deltaTime * 10f;

            target.localScale = Vector3.Lerp(startScale, endScale, t);

            target.localRotation = Quaternion.Slerp(startRot, endRot, t);

            yield return null;

        }

        target.localScale = endScale;

        target.localRotation = endRot;

    }

}