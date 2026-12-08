using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ToggleSelectionUpdater : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    [Header("Sprites")]
    [SerializeField] private Sprite offUnselected;
    [SerializeField] private Sprite onUnselected;
    [SerializeField] private Sprite offSelected;
    [SerializeField] private Sprite onSelected;

    [Header("Links")]
    [SerializeField] private Toggle toggle;
    [SerializeField] private Image background;
    [SerializeField] private Image checkmark;

    private void Reset()
    {
        if (toggle == null) toggle = GetComponent<Toggle>();
        if (background == null) background = GetComponentsInChildren<Image>()[0];
        if (checkmark == null) checkmark = GetComponentsInChildren<Image>()[1];
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (toggle.isOn)
        {
            checkmark.sprite = onSelected;
            background.sprite = onSelected;
        }
        else
        {
            checkmark.sprite = offSelected;
            background.sprite = offSelected;
        }
    }

    public void OnDeselect(BaseEventData eventData)
    {
        if (toggle.isOn)
        {
            checkmark.sprite = onUnselected;
            background.sprite = onUnselected;
        }
        else
        {
            checkmark.sprite = offUnselected;
            background.sprite = offUnselected;
        }
    }

    public void OnToggle()
    {
        if (toggle.isOn)
        {
            checkmark.sprite = onSelected;
            background.sprite = onSelected;
        }
        else
        {
            checkmark.sprite = offSelected;
            background.sprite = offSelected;
        }
    }
}
