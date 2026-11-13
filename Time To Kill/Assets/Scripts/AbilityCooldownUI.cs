using UnityEngine;
using UnityEngine.UI;

public class AbilityCooldownUI : MonoBehaviour
{
    [SerializeField] private float cooldownDuration = 15f;
    //for cooldown ui
    [SerializeField] private Image cooldownFill;

    private float cooldownTimer;
    private bool isOnCooldown;

    private void Start()
    {
        //ability starts ready
        isOnCooldown = false;
        cooldownTimer = 0f;

        if (cooldownFill != null)
            cooldownFill.fillAmount = 1f;
    }

    private void Update()
    {
        if (!isOnCooldown)
            return;

        cooldownTimer -= Time.unscaledDeltaTime;

        cooldownFill.fillAmount =
            1f - Mathf.Clamp01(cooldownTimer / cooldownDuration);

        if (cooldownTimer <= 0f)
        {
            cooldownTimer = 0f;
            isOnCooldown = false;
            cooldownFill.fillAmount = 1f;

            Debug.Log("ability is ready");
        }
    }

    public void StartCooldown()
    {
        if (isOnCooldown)
            return;

        cooldownTimer = cooldownDuration;
        isOnCooldown = true;

        if (cooldownFill != null)
            cooldownFill.fillAmount = 0f;

        Debug.Log("ability cooldown started");
    }
}

