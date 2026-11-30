using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PopupNotif : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI popupText;
    [SerializeField] private string instruction = "void";
    private bool isTriggered = false;
    void Start()
    {
        panel.SetActive(false);
    }

    private void Update()
    {
        if (isTriggered && Keyboard.current.eKey.wasPressedThisFrame)
        {
            panel.SetActive(false);
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            popupText.text = instruction;
            panel.SetActive(true);
            isTriggered = true;
        }
    }


}
