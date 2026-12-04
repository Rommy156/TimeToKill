using System.Collections;
using TMPro;
using UnityEngine;
public class PickupNotification : MonoBehaviour
{
    //ui
    [SerializeField] private TMP_Text notificationText;
    [SerializeField] private CanvasGroup canvasGroup;
    //notification settings
    [SerializeField] private float displayDuration = 1.5f;
    [SerializeField] private float fadeDuration = 0.4f;
    private Coroutine notificationRoutine;
    private void Awake()
    {
        canvasGroup.alpha = 0f;
    }

    public void ShowTimePickup(float timeAdded)
    {
        int seconds = Mathf.RoundToInt(timeAdded);

        notificationText.text = "+" + seconds + " TIME ORB";

        if (notificationRoutine != null)
        {
            StopCoroutine(notificationRoutine);
        }

        notificationRoutine = StartCoroutine(ShowNotification());
    }

    private IEnumerator ShowNotification()
    {
        canvasGroup.alpha = 1f;

        yield return new WaitForSeconds(displayDuration);

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = 1f - (elapsed / fadeDuration);

            yield return null;
        }

        canvasGroup.alpha = 0f;
        notificationRoutine = null;
    }
}
