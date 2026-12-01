/*
 * BY: CIARAN MCILVANEY
 * Access Granted UI Script
 *
 * When the lever is activated the popup slides in from the right side of the screen and fades in.
 * It stays on screen for a few seconds before sliding away and disappearing again.
 */

using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class AccessGrantedUI : MonoBehaviour
{
    [Header("UI References")]

    // The popup that we want to move around
    [SerializeField] private RectTransform popupRect;


    [Header("Popup Animation Settings")]

    // How far the popup starts outside of the screen
    [SerializeField] private float slideDistance;

    // How long it takes to slide onto the screen
    [SerializeField] private float slideDuration;

    // How long the popup stays visible
    [SerializeField] private float displayDuration;


    // Controls how transparent our popup is
    private CanvasGroup canvasGroup;

    // Remembers where the popup should normally sit
    private Vector2 shownPosition;

    // Remembers where the popup starts off-screen
    private Vector2 hiddenPosition;

    // Keeps track of the current animation
    private Coroutine popupAnimation;


    private void Awake()
    {
        // Find the CanvasGroup attached to our popup
        canvasGroup = GetComponent<CanvasGroup>();

        // Remember the popups position in Canvas
        shownPosition = popupRect.anchoredPosition;

        // Move the hidden position to the right
        hiddenPosition = shownPosition + Vector2.right * slideDistance;

        // Hide the popup when the level first starts
        HidePopup();
    }


    private void HidePopup()
    {
        // Move the popup outside the screen
        popupRect.anchoredPosition = hiddenPosition;

        // Make the popup completely invisible
        canvasGroup.alpha = 0f;

        // Make sure it cannot block any UI interactions
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }


    public void ShowPopup()
    {
        // If an animation is already playing stop it
        if (popupAnimation != null)
        {
            StopCoroutine(popupAnimation);
        }

        // Start our popup animation
        popupAnimation = StartCoroutine(AnimatePopup());
    }


    private IEnumerator AnimatePopup()
    {
        // Make sure the popup starts hidden
        HidePopup();

        // Keep track of how far through the animation we are
        float timer = 0f;

        // Prevent animation duration from being zero
        float duration = Mathf.Max(0.01f, slideDuration);

        // Move the popup onto the screen while fading it in
        while (timer < duration)
        {
            // Count how much time has passed
            timer += Time.unscaledDeltaTime;

            // Work out progress between 0 and 1
            float progress = Mathf.Clamp01(timer / duration);

            // Make the movement a little smoother
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

            // Move the popup towards its normal position
            popupRect.anchoredPosition = Vector2.Lerp(hiddenPosition, shownPosition, smoothProgress);

            // Slowly make the popup visible
            canvasGroup.alpha = progress;

            yield return null;
        }


        // Make sure the popup is fully visible
        popupRect.anchoredPosition = shownPosition;
        canvasGroup.alpha = 1f;

        // Keep the popup visible for a few seconds
        yield return new WaitForSecondsRealtime(displayDuration);

        // Reset our animation timer
        timer = 0f;

        // Move the popup back off screen while fading away
        while (timer < duration)
        {
            // Count how much time has passed
            timer += Time.unscaledDeltaTime;

            // Work out our progress
            float progress = Mathf.Clamp01(timer / duration);

            // Smooth out the movement
            float smoothProgress = Mathf.SmoothStep(0f, 1f, progress);

            // Move the popup back to its hidden position
            popupRect.anchoredPosition = Vector2.Lerp(shownPosition, hiddenPosition, smoothProgress);

            // Slowly make the popup invisible
            canvasGroup.alpha = 1f - progress;

            yield return null;
        }

        // Make sure the popup is completely hidden again
        HidePopup();

        // The animation is finished
        popupAnimation = null;
    }
}
