using TMPro;
using UnityEngine;

public class ArtifactCounter : MonoBehaviour
{
    public static ArtifactCounter Instance { get; private set; }
    //for artifact currency
    [SerializeField] private int currencyPerArtifact = 500;
    [SerializeField] private TMP_Text artifactText;

    private int artifactCount;
    private int currency;

    public int ArtifactCount => artifactCount;
    public int Currency => currency;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void AddArtifact()
    {
        artifactCount++;
        currency += currencyPerArtifact;

        UpdateDisplay();

        Debug.Log("Artifact collected!");
        Debug.Log("Artifacts: " + artifactCount);
        Debug.Log("Artifact Currency: " + currency);
    }

    public bool CanAfford(int cost)
    {
        return currency >= cost;
    }

    public bool TrySpend(int cost)
    {
        if (cost < 0 || !CanAfford(cost))
        {
            return false;
        }

        currency -= cost;
        UpdateDisplay();

        Debug.Log("Remaining Artifact Currency: " + currency);
        return true;
    }

    public void ResetForNextLevel()
    {
        artifactCount = 0;
        currency = 0;

        UpdateDisplay();

        Debug.Log("Artifact currency reset for next level.");
    }

    private void UpdateDisplay()
    {
        if (artifactText != null)
        {
            artifactText.text = "Artifacts: " + artifactCount +" | Currency:"+ currency;
        }
    }
}
