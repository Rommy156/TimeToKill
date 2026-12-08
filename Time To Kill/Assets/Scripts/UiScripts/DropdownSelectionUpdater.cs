using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DropdownSelectionUpdater : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    [Header("Sprites")]
    [SerializeField] private Sprite unselected;
    [SerializeField] private Sprite selected;

    public void OnSelect(BaseEventData eventData)
    {
        gameObject.GetComponent<Image>().sprite = selected;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        gameObject.GetComponent<Image>().sprite = unselected;
    }
}
