using UnityEngine;
using System.Collections.Generic;
using System;

[CreateAssetMenu(fileName = "playerStatus", menuName = "Status/playerStatus")]
public class playerStatus : ScriptableObject
{
    [Header("Basic Info")]
    public string characterName;
    [TextArea(3, 5)] public string description;
    public int level;
    public int exp;
    public int PassiveSkillPoints;

    [Header("Status")]
    public float maxHealth;
    public float stamina;
    public float baseAttack;
    public float ElementalBonus;
    [Range(0f, 100f)] public float CritRate;
    public float CritDamage;
    [Range(0f, 100f)] public float Luck;
    public float Defend;
    [Range(0f, 100f)] public float ResistanceDamage;

    #region  Status
    private Dictionary<StatusType, float> bonusStatus = new Dictionary<StatusType, float>();
    // Base 

    public float GetBase(StatusType type)
    {
        switch (type)
        {
            case StatusType.Health: return maxHealth;
            case StatusType.Attack: return baseAttack;
            case StatusType.ElementalBonus: return ElementalBonus;
            case StatusType.Defend: return Defend;
            case StatusType.CritRate: return CritRate;
            case StatusType.CritDamage: return CritDamage;
            case StatusType.Luck: return Luck;
            case StatusType.ResistanceDamage: return ResistanceDamage;
        }
        return 0f;
    }

    // Add Bonus
    public void AddBonus(StatusType _Type, float _value)
    {
        if (bonusStatus.ContainsKey(_Type))
        {
            bonusStatus[_Type] += _value;
        }
        else
        {
            bonusStatus[_Type] = _value;
        }

        NotifyStatusChanged();
    }

    // Clean Bonus
    public void CleanBonus()
    {
        bonusStatus.Clear();
        NotifyStatusChanged();
    }

    // Get Bonus
    public float GetBonus(StatusType _Type)
    {
        if (bonusStatus.ContainsKey(_Type))
        {
            return bonusStatus[_Type];
        }
        return 0f;
    }

    // Update Bonus base on the current status
    public float UpdateBonus(StatusType _Type)
    {
        switch (_Type)
        {
            case StatusType.Health:
                return maxHealth += GetBonus(StatusType.Health);
            case StatusType.Attack:
                return baseAttack += GetBonus(StatusType.Attack);
            case StatusType.ElementalBonus:
                return ElementalBonus += GetBonus(StatusType.ElementalBonus);
            case StatusType.Defend:
                return Defend += GetBonus(StatusType.Defend);
            case StatusType.CritRate:
                return CritRate += GetBonus(StatusType.CritRate);
            case StatusType.CritDamage:
                return CritDamage += GetBonus(StatusType.CritDamage);
            case StatusType.Luck:
                return Luck += GetBonus(StatusType.Luck);
            case StatusType.ResistanceDamage:
                return ResistanceDamage += GetBonus(StatusType.ResistanceDamage);
        }
        return 0f;
    }

    // Get Final Status
    public float GetFinal(StatusType type)
    {
        return GetBase(type) + GetBonus(type);
    }


    #endregion
    public event Action OnStatusUpdated;
    public void NotifyStatusChanged()
    {
        OnStatusUpdated?.Invoke();
    }
    private void OnValidate()
    {
        if (Application.isPlaying)
        {
            OnStatusUpdated?.Invoke();
        }
    }
}
