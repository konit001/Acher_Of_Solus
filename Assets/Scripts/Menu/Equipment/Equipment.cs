using TMPro;
using UnityEngine.UI;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public enum Hand { Left, Right }

[System.Serializable]
public class WeaponSocket
{
    public Hand hand;
    public ItemSlot menuSlot;
    public ItemSlot hudSlot;
    [System.NonSerialized] public BaseItemData item;
}

[System.Serializable]
public class ArtifactSocket
{
    public ArtifactType type;
    public ItemSlot slot;
    [System.NonSerialized] public BaseItemData item;
}

[System.Serializable]
public class SkillSocket
{
    public Hand hand;
    public SkillSlot menuSlot;
    public SkillSlot hudSlot;
}

public class Equipment : MonoBehaviour
{
    [Header("Equipment Layout")]
    public RectTransform _EquipmentLayout;
    public WeaponSocket[] _WeaponSlot;
    public ArtifactSocket[] _ArtifactSlot;

    [Header("Skill Layout")]
    public RectTransform _SkillLayout;
    public SkillSocket[] _SkillSlot;

    [Header("Item Layout")]
    public RectTransform _SlotLayout;
    public List<BaseItemData> Weapon = new List<BaseItemData>();
    public List<BaseItemData> Artifact = new List<BaseItemData>();

    [Header("Equip & Upgrade Layout")]
    public Upgrade _upgrade;
    public RectTransform _UpgradeLayout;
    public TextMeshProUGUI _Name;
    public Image _sprite;
    public TextMeshProUGUI _Des;
    public Button _EquipButton;
    public Button _UnEquipButton;
    public BaseItemData _Object; // What Item is Upgrade 

    [Space(20)]
    public GameObject _SlotPrefab;

    [Space(20)]
    public Button _CloseArea;

    private Dictionary<BaseItemData, int> amounts = new Dictionary<BaseItemData, int>();
    private Dictionary<BaseItemData, ItemSlot> slots = new Dictionary<BaseItemData, ItemSlot>();
    public event System.Action OnChanged;

    void Awake()
    {
        _CloseArea.onClick.AddListener(CloseUpgradeLayout);

        foreach (WeaponSocket socket in _WeaponSlot)
        {
            socket.menuSlot.OnSelected = item => ShowData(item, true);
        }

        foreach (ArtifactSocket socket in _ArtifactSlot)
        {
            socket.slot.OnSelected = item => ShowData(item, true);
        }

        _EquipButton.onClick.AddListener(() =>
        {
            Equip(_Object);
            CloseUpgradeLayout();
        });

        _UnEquipButton.onClick.AddListener(() =>
        {
            Unequip(_Object);
            CloseUpgradeLayout();
        });

        CloseUpgradeLayout();

        _upgrade.OnLevelChanged += RefreshSkillSlots;
        RefreshSkillSlots();
    }

    // Add Weapon and Artifact To Equipment's Inventory
    public void AddEquipmentItem(BaseItemData item, int amount = 1)
    {
        if (!amounts.ContainsKey(item))
        {
            if (item.itemType == ItemType.Weapon)
            {
                Weapon.Add(item);
            }
            else
            {
                Artifact.Add(item);
            }

            amounts[item] = 0;
            CreateSlot(item);
        }

        amounts[item] += amount;
        slots[item].SetItem(item, amounts[item]);
        OnChanged?.Invoke();
    }
    // Remote item slot when equip
    public void RemoveItem(BaseItemData item, int amount = 1)
    {
        if (item == null || !amounts.ContainsKey(item)) return;
        amounts[item] -= amount;

        if (amounts[item] > 0)
        {
            slots[item].SetItem(item, amounts[item]);
        }
        else
        {
            Destroy(slots[item].gameObject);
            slots.Remove(item);
            amounts.Remove(item);

            if (item.itemType == ItemType.Weapon)
            {
                Weapon.Remove(item);
            }
            else
            {
                Artifact.Remove(item);
            }
        }

        OnChanged?.Invoke();
    }

    // create Slot when item add to inventory
    public void CreateSlot(BaseItemData item)
    {
        GameObject slotObject = Instantiate(_SlotPrefab, _SlotLayout);
        ItemSlot slot = slotObject.GetComponent<ItemSlot>();
        slot.OnSelected = chosen => ShowData(chosen, false);
        slots[item] = slot;
    }

    // ShowData When selected
    private void ShowData(BaseItemData item, bool equipped)
    {
        this._Object = item;

        this._Name.text = item.itemName;
        this._sprite.sprite = item.itemImage;

        if (item.itemType == ItemType.Weapon)
        {
            this._Des.text = item.description;
        }
        else if (item.itemType == ItemType.Artifact)
        {
            artifactData artifact = item as artifactData;
            this._Des.text = artifact != null ? artifact._ArtifactDescription : "";
        }

        this._EquipButton.gameObject.SetActive(!equipped);
        this._UnEquipButton.gameObject.SetActive(equipped);

        this._UpgradeLayout.gameObject.SetActive(true);
        _upgrade.Show(item);
    }

    public void CloseUpgradeLayout()
    {
        _UpgradeLayout.gameObject.SetActive(false);
    }

    void OnDisable() => CloseUpgradeLayout();

    // Equip waepon and artifact ( button )
    public void Equip(BaseItemData item, Hand? hand = null)
    {
        if (item == null) return;
        if (item.itemType == ItemType.Weapon)
        {
            var Target = hand.HasValue
    ? _WeaponSlot.First(s => s.hand == hand.Value)
    : _WeaponSlot.FirstOrDefault(s => s.item == null) ?? _WeaponSlot[0];

            if (Target.item != null) AddEquipmentItem(Target.item);

            Target.item = item;
            Target.menuSlot.SetItem(item, 1, false);
            if (Target.hudSlot != null) Target.hudSlot.SetItem(item, 1, false);
        }

        else if (item.itemType == ItemType.Artifact)
        {
            artifactData artifact = item as artifactData;
            ArtifactSocket target = artifact == null ? null : _ArtifactSlot.FirstOrDefault(s => s.type == artifact._ArtifactType);

            if (target == null) return;

            if (target.item != null) AddEquipmentItem(target.item);
            target.item = item;
            target.slot.SetItem(item, 1, false);
        }
        else return;
        RemoveItem(item);
        RefreshSkillSlots();
    }

    // Unequip waepon and artifact ( button )
    public void Unequip(BaseItemData item)
    {
        if (item == null) return;
        if (item.itemType == ItemType.Weapon)
        {
            WeaponSocket socket = _WeaponSlot.FirstOrDefault(s => s.item == item);
            if (socket == null) return;

            socket.item = null;
            socket.menuSlot.Clear();
            if (socket.hudSlot != null) socket.hudSlot.Clear();
        }

        else if (item.itemType == ItemType.Artifact)
        {
            ArtifactSocket socket = _ArtifactSlot.FirstOrDefault(s => s.item == item);
            if (socket == null) return;

            socket.item = null;
            socket.slot.Clear();
        }
        else return;
        AddEquipmentItem(item);
        RefreshSkillSlots();
    }

    // Weapon in hand
    public weaponsData GetWeapon(Hand hand)
    {
        WeaponSocket socket = _WeaponSlot.FirstOrDefault(s => s.hand == hand);
        if (socket == null) return null;

        return socket.item as weaponsData;
    }

    // Skill Slot
    private void RefreshSkillSlots()
    {
        foreach (SkillSocket socket in _SkillSlot)
        {
            weaponsData weapon = GetWeapon(socket.hand);
            SkillData skill = weapon != null ? weapon.skill : null;
            bool unlocked = skill != null && skill.GetStage(_upgrade.GetLevel(weapon)) != null;

            socket.menuSlot.Set(skill, unlocked);
            socket.hudSlot.Set(skill, unlocked);
        }
    }

    // How Many Item in Equipment's Inventory
    public int GetAmount(BaseItemData item)
    {
        return item != null && amounts.TryGetValue(item, out int amount) ? amount : 0;
    }
}
