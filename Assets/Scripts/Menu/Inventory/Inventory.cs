using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine;

// Item = Coin, Material, Consumable // Key Item = KeyItem
public class Inventory : MonoBehaviour
{
    [Header("Item")]
    public RectTransform _ItemLayout;
    public List<BaseItemData> _Item = new List<BaseItemData>();

    [Header("Key Item")]
    public RectTransform _KeyItemLayout;
    public List<BaseItemData> _KeyItem = new List<BaseItemData>();

    [Space(20)]
    [SerializeField] private GameObject SlotPrefab;

    [Header("Selected Item")]
    public TextMeshProUGUI _Name;
    public Image _Sprite;
    public TextMeshProUGUI _DesName;
    public BaseItemData _Object; // What Item is Select 

    private Dictionary<BaseItemData, int> amounts = new Dictionary<BaseItemData, int>();
    private Dictionary<BaseItemData, ItemSlot> slots = new Dictionary<BaseItemData, ItemSlot>();
    public event System.Action OnChanged;

    // Add Item to Inventory
    public void AddItem(BaseItemData item, int amount = 1)
    {
        if (!amounts.ContainsKey(item))
        {
            _Item.Add(item);
            amounts[item] = 0;
            CreateItemSlot(item);
        }

        amounts[item] += amount;
        slots[item].SetItem(item, amounts[item]);
        OnChanged?.Invoke();
    }


    // Remove count of the item when using it // Not Delete the slot when it have 0 count if you uesd to have this item in inventory
    public void RemoveItem(BaseItemData item, int amount = 1)
    {
        amounts[item] = Mathf.Max(0, amounts[item] - amount);
        slots[item].SetItem(item, amounts[item]);
        OnChanged?.Invoke();
    }

    // Add Key Item to Inventory
    public void AddKeyItem(BaseItemData item)
    {
        if (item == null || _KeyItem.Contains(item)) return;

        _KeyItem.Add(item);
        CreateKeyItemSlot(item);
        OnChanged?.Invoke();
    }


    // Create Item Slot when item add to inventory
    private void CreateItemSlot(BaseItemData item)
    {
        GameObject slotObject = Instantiate(SlotPrefab, _ItemLayout);
        ItemSlot slot = slotObject.GetComponent<ItemSlot>();
        slot.OnSelected = ShowData;
        slots[item] = slot;
    }

    // Create Key Item Slot when item add to inventory
    private void CreateKeyItemSlot(BaseItemData item)
    {
        GameObject slotObject = Instantiate(SlotPrefab, _KeyItemLayout);
        ItemSlot slot = slotObject.GetComponent<ItemSlot>();
        slot.SetItem(item, 1);
        slot.OnSelected = ShowData;
    }


    // Show a data of the item when select it // if it is Key Item dont show the count 
    public void ShowData(BaseItemData item)
    {
        this._Object = item;
        this._Name.text = item.itemName;

        _Sprite.color = new Color(_Sprite.color.r, _Sprite.color.g, _Sprite.color.b, 1f);
        this._Sprite.sprite = item.itemImage;

        this._DesName.text = item.description;
    }

    // How Many Item in Inventory
    public int GetAmount(BaseItemData item)
    {
        return item != null && amounts.TryGetValue(item, out int amount) ? amount : 0;
    }

}
