using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Upgrade : MonoBehaviour
{
    [Header("Upgrade")]
    [SerializeField] private Inventory _inventory;
    [SerializeField] private CoinManager _coin;
    public TextMeshProUGUI _Level;
    public Button _UpgradeButton;
    public RectTransform _MaterialLayout;
    public MaterialSlot _MaterialPrefab;
    public BaseItemData _Object;

    [Header("Skill")]
    public RectTransform _SkillLayout;
    public RectTransform _SkillRowParent;
    public SkillRow _SkillRowPrefab;

    private Dictionary<BaseItemData, int> Level = new Dictionary<BaseItemData, int>();
    private List<MaterialSlot> materialRows = new List<MaterialSlot>();
    private List<SkillRow> skillRows = new List<SkillRow>();
    public event System.Action OnLevelChanged;

    void Start()
    {
        _UpgradeButton.onClick.AddListener(UpgradeItem);
    }

    // Upgrade weapon and artifact by material ( Botton ) 
    public void UpgradeItem()
    {
        ItemLevelData data = GetLevelData(_Object);
        if (data == null) return;
        int _level = GetLevel(_Object);
        if (_level >= data.maxLevel) return;

        UpgradeStep step = data.GetStep(_level);
        if (step == null || !CanUpgrade(step)) return;

        foreach (MaterialCost cost in step.materials)
        {
            if (cost.material == null) continue;
            _inventory.RemoveItem(cost.material, cost.amount);
        }

        _coin.SpendCoin(step.coinCost);

        Level[_Object] = _level + 1;
        OnLevelChanged?.Invoke();
        Refresh();
        RefreshSkills();
    }

    // Can Upgrade
    public bool CanUpgrade(UpgradeStep step)
    {
        foreach (MaterialCost cost in step.materials)
        {
            if (_inventory.GetAmount(cost.material) < cost.amount) return false;
        }

        return _coin.HasCoin(step.coinCost);
    }

    // Get Level for each Item
    public int GetLevel(BaseItemData item)
    {
        if (Level.TryGetValue(item, out int level)) return level;
        if (item is weaponsData weapon) return weapon.level;
        if (item is artifactData artifact) return artifact.level;
        return 0;
    }

    // Know a ItemLevelData for each Item
    public ItemLevelData GetLevelData(BaseItemData item)
    {
        if (item is weaponsData weapon) return weapon.levelData;
        if (item is artifactData artifact) return artifact.levelData;
        return null;
    }

    // Show other infomation form Upgrade Layout in Equipment Script
    public void Show(BaseItemData item)
    {
        this._Object = item;

        bool hasLevelData = GetLevelData(item) != null;
        this._Level.gameObject.SetActive(hasLevelData);
        this._MaterialLayout.gameObject.SetActive(hasLevelData);
        this._UpgradeButton.gameObject.SetActive(hasLevelData);

        if (hasLevelData) Refresh();
        RefreshSkills();
    }

    // Refresh Ui
    public void Refresh()
    {
        ItemLevelData data = GetLevelData(_Object);
        int _level = GetLevel(_Object);
        _Level.text = "Lv " + _level + "/" + data.maxLevel;

        UpgradeStep step = null;
        if (_level < data.maxLevel) step = data.GetStep(_level);

        int used = 0;
        if (step != null) used = step.materials.Count;

        for (int i = 0; i < used; i++)
        {
            if (materialRows.Count <= i) materialRows.Add(Instantiate(_MaterialPrefab, _MaterialLayout));

            MaterialCost cost = step.materials[i];
            int have = _inventory.GetAmount(cost.material);

            materialRows[i].Show();
            materialRows[i].SetIcon(cost.material != null ? cost.material.itemImage : null);
            materialRows[i].SetFill(cost.amount > 0 ? (float)have / cost.amount : 1f);
            materialRows[i].SetAmount(have, cost.amount);
        }

        for (int i = used; i < materialRows.Count; i++)
        {
            materialRows[i].Hide();
        }

        this._UpgradeButton.interactable = step != null && CanUpgrade(step);
    }

    // Show skill of the weapon and each stage ( locked / unlocked )
    private void RefreshSkills()
    {
        weaponsData weapon = _Object as weaponsData;
        bool hasSkill = weapon != null && weapon.skill != null;

        _SkillLayout.gameObject.SetActive(hasSkill);
        if (!hasSkill) return;

        SkillData skill = weapon.skill;
        int level = GetLevel(weapon);

        for (int i = 0; i < skill.stages.Count; i++)
        {
            if (skillRows.Count <= i) skillRows.Add(Instantiate(_SkillRowPrefab, _SkillRowParent));

            skillRows[i].Show();
            skillRows[i].Set(skill.stages[i], skill.stages[i].requiredLevel <= level, skill.icon);
        }

        for (int i = skill.stages.Count; i < skillRows.Count; i++)
        {
            skillRows[i].Hide();
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(_SkillLayout);
    }
}
