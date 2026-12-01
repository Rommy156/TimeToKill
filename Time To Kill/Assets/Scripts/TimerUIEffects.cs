/*
 * BY: CIARAN MCILVANEY
 * Timer UI Effects Script
 *
 * This script controls the visual effects for our game timer.
 * When the player starts running low on time, the timer will slowly pulse. Once the time becomes critical it pulses faster.
 * When the player gets hit and loses time the timer will flash red, shake a little, and show how much time was lost.
 * When the player gains time, the timer will flash cyan and show how much time was added.
 */

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimerUIEffects : MonoBehaviour
{
    [Header("Timer References")]

    // GameTimer script that controls our time
    [SerializeField] private GameTimer gameTimer;

    // Holds the timer background and the timer numbers together which lets us shake and resize both at the same time
    [SerializeField] private RectTransform timerVisualRoot;

    // A transparent image that flashes when something happens
    [SerializeField] private Image flashOverlay;

    // The little text that shows +#s or -#s
    [SerializeField] private TextMeshProUGUI timeChangeText;


    [Header("Timer Pulse Settings")]

    // How much bigger the timer gets when time is getting low
    [SerializeField] private float warningPulseAmount;

    // How much bigger the timer gets when time is critical
    [SerializeField] private float criticalPulseAmount;

    // How many times the yellow timer pulses every second
    [SerializeField] private float warningPulseSpeed;

    // How many times the red timer pulses every second
    [SerializeField] private float criticalPulseSpeed;


    [Header("Flash Settings")]

    // How long the timer flash lasts
    [SerializeField] private float flashDuration;

    // How visible the flash will be
    [SerializeField] private float flashOpacity;


    [Header("Shake Settings")]

    // How long the timer shakes after taking damage
    [SerializeField] private float shakeDuration;

    // How far the timer shakes left and right
    [SerializeField] private float shakeDistance;


    [Header("Floating Text Settings")]

    // How long the +#s or -#s text stays on screen
    [SerializeField] private float textDuration;

    // How far the text moves upwards before disappearing
    [SerializeField] private float textRiseDistance;


    [Header("Effect Colours")]

    // Red is used whenever the player loses time
    [SerializeField] private Color damageColor;

    // Cyan is used whenever the player gains time
    [SerializeField] private Color gainColor;

    // Yellow is used when we enter the warning state
    [SerializeField] private Color warningColor;

    // Need these so they can return to their normal positions
    private Vector2 startingTimerPosition;
    private Vector3 startingTimerScale;
    private Vector2 startingTextPosition;


    // These remember how much time is left in each animation
    private float flashTimer;
    private float shakeTimer;
    private float floatingTextTimer;


    // Remember which colours the current effects are using
    private Color currentFlashColor;
    private Color currentTextColor;


    // Remembers which timer state we were in previously
    private int previousTimerState = -1;


    private void Awake()
    {
        // Remember the timer's normal position and size
        if (timerVisualRoot != null)
        {
            startingTimerPosition = timerVisualRoot.anchoredPosition;
            startingTimerScale = timerVisualRoot.localScale;
        }

        // Remember where the floating text starts
        if (timeChangeText != null)
        {
            startingTextPosition = timeChangeText.rectTransform.anchoredPosition;

            // Hide the text until the player gains or loses time
            timeChangeText.alpha = 0f;

            // Stops the text from blocking mouse clicks
            timeChangeText.raycastTarget = false;
        }

        // Hide the flash image when the game starts
        if (flashOverlay != null)
        {
            flashOverlay.color = Color.clear;

            // Stops the image from blocking UI interactions
            flashOverlay.raycastTarget = false;
        }
    }

    private void OnEnable()
    { 
        // Listen for whenever GameTimer adds time
        gameTimer.TimeAdded += OnTimeAdded;

        // Listen for whenever GameTimer removes time
        gameTimer.TimeRemoved += OnTimeRemoved;
    }

    private void OnDisable()
    {
        // Stop listening if this script gets disabled
        if (gameTimer != null)
        {
            gameTimer.TimeAdded -= OnTimeAdded;
            gameTimer.TimeRemoved -= OnTimeRemoved;
        }

        // Put the timer back where it normally belongs
        if (timerVisualRoot != null)
        {
            timerVisualRoot.anchoredPosition = startingTimerPosition;
            timerVisualRoot.localScale = startingTimerScale;
        }
    }

    private void Update()
    {
        // Use unscaled time so the UI effects can finish even if the game is paused after a hit
        float deltaTime = Time.unscaledDeltaTime;

        // Find out whether our timer is blue yellow or red
        int timerState = GetTimerState();

        // Check whether the timer just entered a different state
        if (previousTimerState != -1 && timerState != previousTimerState)
        {
            // Only play a state flash if another flash isn't happening
            if (flashTimer <= 0f)
            {
                // We just entered the yellow warning state
                if (timerState == 1)
                {
                    StartFlash(warningColor);
                }

                // We just entered the red critical state
                if (timerState == 2)
                {
                    StartFlash(damageColor);
                }
            }
        }

        // Remember our current state for the next frame
        previousTimerState = timerState;

        // Update all of our visual effects
        UpdatePulse(timerState);
        UpdateShake(deltaTime);
        UpdateFlash(deltaTime);
        UpdateFloatingText(deltaTime);
    }

    private int GetTimerState()
    {
        // Get the actual amount of time from GameTimer
        float remainingTime = gameTimer.GetCurrentTime();

        // If time is below the critical limit return 2
        if (remainingTime <= gameTimer.GetCriticalTime())
        {
            return 2;
        }

        // If time is below the warning limit return 1
        if (remainingTime <= gameTimer.GetWarningTime())
        {
            return 1;
        }

        // Otherwise the timer is normal
        return 0;
    }

    private void UpdatePulse(int timerState)
    {
        // We need the timer object to resize it
        if (timerVisualRoot == null)
        {
            return;
        }

        // By default there is no pulsing
        float pulseAmount = 0f;
        float pulseSpeed = 0f;

        // Yellow timer gets a slow and small pulse
        if (timerState == 1)
        {
            pulseAmount = warningPulseAmount;
            pulseSpeed = warningPulseSpeed;
        }

        // Red timer gets a faster and bigger pulse
        else if (timerState == 2)
        {
            pulseAmount = criticalPulseAmount;
            pulseSpeed = criticalPulseSpeed;
        }

        // This remembers how far through the pulse we are
        float pulse = 0f;

        // Only pulse if we are in yellow or red
        if (timerState != 0)
        {
            // Sin creates a smooth movement between small and big
            pulse = (Mathf.Sin(Time.unscaledTime * pulseSpeed * Mathf.PI * 2f) + 1f) * 0.5f;
        }

        // Resize the timer based on the pulse
        timerVisualRoot.localScale = startingTimerScale * (1f + pulse * pulseAmount);
    }

    private void UpdateShake(float deltaTime)
    {
        // Normally the timer should not move
        float shakeOffset = 0f;

        // Only shake if there is still time left in the animation
        if (shakeTimer > 0f)
        {
            // Work out how strong the shake should be
            float shakeStrength = shakeTimer / Mathf.Max(0.01f, shakeDuration);

            // Move the timer left and right really quickly
            shakeOffset = Mathf.Sin(Time.unscaledTime * 85f) * shakeDistance * shakeStrength;

            // Reduce how much time is left in the shake
            shakeTimer -= deltaTime;
        }

        // Move the timer a little left or right and when the shake ends it returns to the starting position
        timerVisualRoot.anchoredPosition = startingTimerPosition + new Vector2(shakeOffset, 0f);
    }

    private void StartFlash(Color flashColor)
    {
        // Remember what colour we want to flash
        currentFlashColor = flashColor;

        // Restart the flash animation
        flashTimer = flashDuration;
    }

    private void UpdateFlash(float deltaTime)
    {
        // Count down the flash animation
        if (flashTimer > 0f)
        {
            flashTimer -= deltaTime;
        }

        // Work out how visible the flash should be
        float alpha = Mathf.Clamp01(flashTimer / Mathf.Max(0.01f, flashDuration)) * flashOpacity;

        // Apply the colour while changing its transparency
        flashOverlay.color = new Color(currentFlashColor.r, currentFlashColor.g, currentFlashColor.b, alpha);
    }

    private void OnTimeRemoved(float amount)
    {
        // Show how many seconds the player just lost
        ShowFloatingText("-" + amount.ToString("0.#") + "s", damageColor);

        // Flash the timer red
        StartFlash(damageColor);

        // Start shaking the timer
        shakeTimer = shakeDuration;
    }

    private void OnTimeAdded(float amount)
    {
        // Show how many seconds the player just gained
        ShowFloatingText("+" + amount.ToString("0.#") + "s", gainColor);

        // Flash the timer cyan
        StartFlash(gainColor);
    }


    private void ShowFloatingText(string message, Color textColor)
    {
        // Change the text to something like +#s or -#s
        timeChangeText.text = message;

        // Remember which colour it should use
        currentTextColor = textColor;

        // Restart the floating text animation
        floatingTextTimer = textDuration;

        // Move the text back to where it started
        timeChangeText.rectTransform.anchoredPosition = startingTextPosition;

        // Make the text visible again
        timeChangeText.color = textColor;
        timeChangeText.alpha = 1f;
    }


    private void UpdateFloatingText(float deltaTime)
    {
        // Count down how long the text should remain visible
        if (floatingTextTimer > 0f)
        {
            floatingTextTimer -= deltaTime;
        }

        // Work out how much time is left in the animation
        float remaining = Mathf.Clamp01(floatingTextTimer / Mathf.Max(0.01f, textDuration));

        // Convert that into how far through the animation we are
        float progress = 1f - remaining;

        // Slowly move the text upwards
        timeChangeText.rectTransform.anchoredPosition = startingTextPosition + Vector2.up * (textRiseDistance * progress);

        // Keep the correct colour for this effect
        timeChangeText.color = currentTextColor;

        // Fade the text away near the end of the animation
        timeChangeText.alpha = Mathf.Clamp01(remaining * 2f);
    }
}