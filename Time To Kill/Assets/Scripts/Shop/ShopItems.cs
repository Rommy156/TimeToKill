using UnityEngine;

public enum ShopItemType { Weapon, Upgrade, Consumable }

// Enum values are the roll weights: High is 6x as likely as Low.
public enum SpawnChance { Low = 1, Medium = 3, High = 6 }

[CreateAssetMenu(fileName = "NewShopItem", menuName = "Shop/Shop Item")]
public class ShopItem : ScriptableObject
{
    public string itemName;
    [TextArea] public string description;
    public ShopItemType type;

    [Tooltip("Ignored for consumables, which are always stocked.")]
    public SpawnChance spawnChance = SpawnChance.Medium;
    //duygu's change
    [Tooltip("Cost in artifact currency")]
    [Min(0)] public float cost = 500f;

    //[Tooltip("Cost in seconds of time.")]
    //[Min(0)] public float cost = 10f;
    //end
    public Sprite icon;

    public GameObject gameObject;
}