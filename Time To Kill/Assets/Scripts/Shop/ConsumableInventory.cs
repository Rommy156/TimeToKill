using UnityEngine;

public class ConsumableInventory : MonoBehaviour
{
    [System.Serializable]
    public class ConsumableSlot
    {
        public ShopItem item;
        public int amount;
    }
    [SerializeField] private ConsumableSlot[] slots = new ConsumableSlot[3];
    private void Awake()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = new ConsumableSlot();
            }
        }
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            UseSlot(0);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            UseSlot(1);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            UseSlot(2);
    }
    public void AddConsumable(ShopItem item)
    {
        if (item == null || item.type != ShopItemType.Consumable)
        {
            Debug.LogWarning("invalid consumable item");
            return;
        }

        //add to an existing slot if the same item is already there
        foreach (ConsumableSlot slot in slots)
        {
            if (slot.item == item)
            {
                slot.amount++;
                Debug.Log(item.itemName + " amount: " + slot.amount);
                return;
            }
        }

        //find an empty slot
        foreach (ConsumableSlot slot in slots)
        {
            if (slot.item == null)
            {
                slot.item = item;
                slot.amount = 1;

                Debug.Log(item.itemName + " added to inventory");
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

        Debug.Log("Using " + slot.item.itemName);

        slot.amount--;

        if (slot.amount <= 0)
        {
            slot.amount = 0;
            slot.item = null;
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
