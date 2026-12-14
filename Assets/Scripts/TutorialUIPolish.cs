using UnityEngine;

using UnityEngine.UI;

using TMPro;



public class TutorialUIPolish : MonoBehaviour

{

    public Color cardBorderColor = new Color(0.96f, 0.78f, 0.12f, 1f);



    private GameObject cardObj;

    private RectTransform promptTransform;



    private void OnEnable()

    {

        if (cardObj == null)

        {

            // Build the Lego-bordered card inside Panel, behind all text lines

            cardObj = new GameObject("TutorialCardFrame", typeof(RectTransform), typeof(Image), typeof(Outline));

            cardObj.transform.SetParent(transform.parent, false);

            cardObj.transform.SetAsFirstSibling();



            RectTransform cardRT = cardObj.GetComponent<RectTransform>();

            cardRT.anchorMin = new Vector2(0.08f, 0.08f);

            cardRT.anchorMax = new Vector2(0.92f, 0.92f);

            cardRT.offsetMin = Vector2.zero;

            cardRT.offsetMax = Vector2.zero;



            Image cardImg = cardObj.GetComponent<Image>();

            cardImg.color = new Color(0.11f, 0.13f, 0.18f, 0.95f);

            cardImg.raycastTarget = false;



            Outline border = cardObj.GetComponent<Outline>();

            border.effectColor = cardBorderColor;

            border.effectDistance = new Vector2(12f, -12f);



            Color[] legoColors = {

 new Color(0.85f, 0.12f, 0.12f),

 new Color(0.0f, 0.42f, 0.85f),

 new Color(0.96f, 0.78f, 0.12f),

 new Color(0.05f, 0.65f, 0.28f)

 };



            for (int i = 0; i < 4; i++)

            {

                GameObject strip = new GameObject($"LegoHeader_{i}", typeof(RectTransform), typeof(Image));

                strip.transform.SetParent(cardObj.transform, false);



                RectTransform sRT = strip.GetComponent<RectTransform>();

                sRT.anchorMin = new Vector2(i * 0.25f, 0.97f);

                sRT.anchorMax = new Vector2((i + 1) * 0.25f, 1.0f);

                sRT.offsetMin = Vector2.zero;

                sRT.offsetMax = Vector2.zero;



                Image sImg = strip.GetComponent<Image>();

                sImg.color = legoColors[i];

                sImg.raycastTarget = false;

            }



            // Find 'CLICK ANYWHERE' sibling text to pulse it

            foreach (TMP_Text t in transform.parent.GetComponentsInChildren<TMP_Text>(true))

            {

                if (t.text.ToUpper().Contains("CLICK ANYWHERE"))

                    promptTransform = t.rectTransform;

            }

            foreach (Text t in transform.parent.GetComponentsInChildren<Text>(true))

            {

                if (t.text.ToUpper().Contains("CLICK ANYWHERE"))

                    promptTransform = t.rectTransform;

            }

        }



        cardObj.SetActive(true);

    }



    private void OnDisable()

    {

        // Automatically hides the card the moment 'Welcome Player!' hides!

        if (cardObj != null) cardObj.SetActive(false);

    }



    private void Update()

    {

        if (promptTransform != null)

        {

            float pulse = 1.0f + (Mathf.Sin(Time.unscaledTime * 5f) * 0.08f);

            promptTransform.localScale = new Vector3(pulse, pulse, 1f);

        }

    }

}