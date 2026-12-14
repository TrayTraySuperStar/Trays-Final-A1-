using UnityEngine;

using UnityEngine.UI;

using UnityEngine.EventSystems;



public class ButtonClickSound : MonoBehaviour, IPointerClickHandler

{

    public AudioClip clickSound;

    private Button uiButton;



    void Awake()

    {

        uiButton = GetComponent<Button>();

    }



    public void OnPointerClick(PointerEventData eventData)

    {

        if (uiButton != null && uiButton.interactable && clickSound != null)

        {

            Vector3 pos = Camera.main != null ? Camera.main.transform.position : Vector3.zero;

            AudioSource.PlayClipAtPoint(clickSound, pos, 1f);

        }

    }

}