using UnityEngine;

public class ItemHub : MonoBehaviour
{
    public static ItemHub instance;

    [Header("Add to")]
    [SerializeField] private Inventory _inventory;
    [SerializeField] private Equipment _equipment;
    [SerializeField] private CoinManager _coin;

    void Awake()
    {
        if(instance == null) instance = this;
        else Destroy(this);
    }
    public void Add(BaseItemData item , int amount = 1)
    {
        switch (item.itemType)
        {
            case ItemType.Material: 
                _inventory.AddItem(item , amount);
                break;
            case ItemType.KeyItem: 
                _inventory.AddKeyItem(item);
                break;
            case ItemType.Coin:
                _coin.AddCoin(amount);
                break;
            case ItemType.Weapon: 
                _equipment.AddEquipmentItem(item , amount);
                break;
            case ItemType.Artifact: 
                _equipment.AddEquipmentItem(item , amount);
                break;

        }
    }
}
