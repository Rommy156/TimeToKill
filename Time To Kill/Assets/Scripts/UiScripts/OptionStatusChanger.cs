using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionStatusChanger : MonoBehaviour
{
    private enum Interactable { Slider, Toggle, Dropdown }
    [SerializeField] private Interactable interactable;
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Toggle toggle;
    [SerializeField] private TMP_Dropdown dropdown;

    // Extra text areas if needed
    [SerializeField] private TextMeshProUGUI[] interactableLabels;
    [SerializeField] private Image[] interactableImages;

    public void OnStatusChange(bool status)
    {
        ChangeAlphas(status);
        switch (interactable)
        {
            case Interactable.Slider:
                ChangeSlider(status);
                break;
            case Interactable.Toggle:
                ChangeToggle(status);
                break;
            case Interactable.Dropdown:
                ChangeDropdown(status);
                break;
        }
        
    }

    private void ChangeSlider(bool status)
    {
        slider.interactable = status;
        inputField.interactable = status;
        ChangeAlphas(!status);
    }

    private void ChangeToggle(bool status)
    {
        toggle.interactable = status;
    }

    private void ChangeDropdown(bool status)
    {
        dropdown.interactable = status;
    }

    private void ChangeAlphas(bool status)
    {
        if (status == true)
        {
            // Maximize all alphas
            foreach (TextMeshProUGUI text in interactableLabels)
            {
                text.alpha = 255f / 255f;
            }
            foreach (Image image in interactableImages)
            {
                image.color = new Color(image.color.r, image.color.g, image.color.b, 255f / 255f);
            }
        }
        else if (status == false)
        {
            // Reduce all alphas to 100
            foreach (TextMeshProUGUI text in interactableLabels)
            {
                text.alpha = 100f / 255f;
            }
            foreach (Image image in interactableImages)
            {
                image.color = new Color(image.color.r, image.color.g, image.color.b, 100f / 255f);
            }
        }
    }
}
