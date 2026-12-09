using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UiSelectOnInteraction : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private EventSystem eventSystem;
    [SerializeField] private Selectable elementToSelect;

    private void Start()
    {
        eventSystem = Object.FindFirstObjectByType<EventSystem>();
        if (eventSystem == null) Debug.Log("Event System missing in scene.", this);
    }

    public void JumpToElement()
    {
        if (eventSystem == null)
        {
            Debug.Log("Event System missing in this object.", this);
            eventSystem = Object.FindFirstObjectByType<EventSystem>();
        }

        if (elementToSelect == null) Debug.Log("No element selected to jump to.", this);

        eventSystem.SetSelectedGameObject(elementToSelect.gameObject);
    }
}
