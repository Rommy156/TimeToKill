using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;


public class ConsumableInventory : MonoBehaviour
{
    [System.Serializable]
    public class ConsumableSlot
    {
        public ShopItem item;
        public int amount;
    }

    //inventory
    [SerializeField] private ConsumableSlot[] slots = new ConsumableSlot[4];

    //referances
    [SerializeField] private GameTimer gameTimer;
    [SerializeField] private QuantumStabilizer quantumStabilizer;
    [SerializeField] private FirstPersonController playerController;
    [SerializeField] private GrenadeThrower grenadeThrower;
    //HUD refs
    [SerializeField] private Image[] slotIcons=new Image[4];
    [SerializeField] private TMP_Text[] amountTexts=new TMP_Text[4];
    [SerializeField] private Image[] slotBackgrounds=new Image[4];
    

    private void Awake()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = new ConsumableSlot();
            }
        }
        RefreshHUD();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            UseSlot(0);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            UseSlot(1);

        if (Keyboard.current.digit3Key.wasPressedThisFrame)

            UseSlot(2);
        if (Keyboard.current.digit4Key.wasPressedThisFrame)
            UseSlot(3);
    }
    public void HandleItemPurchased(ShopItem item)
    {
        if (item == null)
            return;
        if (item.type != ShopItemType.Consumable)
            return;
        AddConsumable(item);

    }
    public void AddConsumable(ShopItem item)
    {
        if (item == null || item.type != ShopItemType.Consumable)
        {
            Debug.LogWarning("nvalid consumable item");
            return;
        }

        foreach (ConsumableSlot slot in slots)
        {
            if (slot.item == item)
            {
                slot.amount++;
                Debug.Log(item.itemName + " amount: " + slot.amount);
                RefreshHUD();
                return;
            }
        }

        foreach (ConsumableSlot slot in slots)
        {
            if (slot.item == null)
            {
                slot.item = item;
                slot.amount = 1;

                Debug.Log(item.itemName + " added to inventory");
                RefreshHUD();
                return;
            }
        }

        Debug.LogWarning("consumable inventory is full");
    }

    private void UseSlot(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Length)
            return;

        ConsumableSlot slot = slots[slotIndex];

        if (slot.item == null || slot.amount <= 0)
            return;

        bool usedSuccessfully = false;

        if (slot.item.itemName == "Quantum Stabilizer")
        {
            if (quantumStabilizer != null && gameTimer != null)
            {
                quantumStabilizer.Use(gameTimer);
                usedSuccessfully = true;
            }
            else
            {
                Debug.LogError("quantum Stabilizer references are missing", this);
            }
        }
        else if (slot.item.itemName == "Rocket Boots")
        {
            if (playerController != null)
            {
                playerController.EnableRocketBoots();
                usedSuccessfully = true;
            }
            else
            {
                Debug.LogError("player controller reference is missing", this);
            }
        }
        else if (slot.item.itemName == "Grenade")
        {
            if (grenadeThrower != null)
            {
                grenadeThrower.UseGrenade();
                usedSuccessfully = true;
            }
            else
            {
                Debug.LogError("grenade thrower reference is missing", this);
            }
        }
        else
        {
            Debug.LogWarning("Unknown consumable: " + slot.item.itemName);
        }

        if (!usedSuccessfully)
            return;

        slot.amount--;

        if (slot.amount <= 0)
        {
            slot.amount = 0;
            slot.item = null;
        }
        RefreshHUD();
    }
    private void RefreshHUD()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            ShopItem item = slots[i].item;
            int amount = slots[i].amount;

            if (i < slotIcons.Length && slotIcons[i] != null)
            {
                slotIcons[i].sprite = item != null ? item.icon : null;
                slotIcons[i].enabled = item != null && item.icon != null;
            }

            if (i < amountTexts.Length && amountTexts[i] != null)
            {
                amountTexts[i].text = "x" + amount;
            }
        }
    }

    public int GetAmount(ShopItem item)
    {
        foreach (ConsumableSlot slot in slots)
        {
            if (slot.item == item)
                return slot.amount;
        }

        return 0;
    }
}
