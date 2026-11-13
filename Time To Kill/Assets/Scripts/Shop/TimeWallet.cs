using System;
using UnityEngine;

/// <summary>
/// Time is both the level timer and the shop currency.
/// Time from the Quantum Stabilizer goes into lockedTime: it keeps you alive
/// but can't be spent in the shop.
/// If you already have a timer script, move this logic into it (or have it call this).
/// </summary>
public class TimeWallet : MonoBehaviour
{
    public static TimeWallet Instance { get; private set; }

    [SerializeField] private float spendableTime = 60f;
    [SerializeField] private float lockedTime = 0f;

    public float SpendableTime => spendableTime;
    public float LockedTime => lockedTime;
    public float TotalTime => spendableTime + lockedTime;

    public event Action OnTimeChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    /// <summary>Orbs, kills, leftover level time.</summary>
    public void AddTime(float seconds)
    {
        spendableTime += seconds;
        OnTimeChanged?.Invoke();
    }

    /// <summary>Quantum Stabilizer: extends the timer but can't be spent.</summary>
    public void AddLockedTime(float seconds)
    {
        lockedTime += seconds;
        OnTimeChanged?.Invoke();
    }

    public bool CanAfford(float cost) => spendableTime >= cost;

    public bool TrySpend(float cost)
    {
        if (!CanAfford(cost)) return false;
        spendableTime -= cost;
        OnTimeChanged?.Invoke();
        return true;
    }

    /// <summary>
    /// Call from your level timer each frame. Drains locked time first so
    /// stabilizer time doesn't eat into what the player can spend later.
    /// Returns true when time has run out.
    /// </summary>
    public bool Drain(float seconds)
    {
        float fromLocked = Mathf.Min(lockedTime, seconds);
        lockedTime -= fromLocked;
        spendableTime = Mathf.Max(0f, spendableTime - (seconds - fromLocked));
        OnTimeChanged?.Invoke();
        return TotalTime <= 0f;
    }
}