using UnityEngine;

public class ShopReceiver : MonoBehaviour
{
    public void Receive(ShopItem item)
    {
        switch (item.type)
        {
            case ShopItemType.Weapon:     /* equip weapon matching item.itemName */ break;
            case ShopItemType.Upgrade:    /* apply/stack upgrade */ break;
            case ShopItemType.Consumable: /* add to slot 1-3 */ break;
        }
        Debug.Log("Bought " + item.itemName);
    }
}