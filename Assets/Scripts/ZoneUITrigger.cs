using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ZoneUITrigger : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private Image forestImage;
    [SerializeField] private Sprite targetSprite;

    public void OnPointerEnter(PointerEventData eventData)
    {
        forestImage.sprite = targetSprite;
        forestImage.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        forestImage.enabled = false;
    }
}