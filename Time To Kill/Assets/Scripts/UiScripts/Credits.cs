using UnityEngine;

public class Credits : MonoBehaviour
{
    private void Start()
    {
        gameObject.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        gameObject.SetActive(false);
    }

    public void OnClickBack()
    {
        gameObject.SetActive(false);
    }
}
