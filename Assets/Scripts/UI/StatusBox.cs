using UnityEngine;
using System;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using System.Linq;


[Serializable]
public class StatUIEntry
{
    public StatusType statusType;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI statusAmount;
}
public class StatusBox : MonoBehaviour, IPointerClickHandler
{
    [Header("--- Data Reference ---")]
    public playerStatus currentPlayerStats;

    [Space(10)]
    [Header("--- Status Box UI ---")]
    public GameObject statusBox;
    public List<StatUIEntry> statusUIList;

    private void Start()
    {
        UpdateTextStatusAmount();
    }
    public void UpdateTextStatusAmount()
    {
        if (currentPlayerStats == null)
        {
            return;
        }
        SetStatUI(StatusType.Health, currentPlayerStats.maxHealth);
        SetStatUI(StatusType.Attack, currentPlayerStats.baseAttack);
        SetStatUI(StatusType.ElementalBonus, currentPlayerStats.ElementalBonus);
        SetStatUI(StatusType.CritRate, currentPlayerStats.CritRate, "{0}%");
        SetStatUI(StatusType.CritDamage, currentPlayerStats.CritDamage, "{0}%");
        SetStatUI(StatusType.Defend, currentPlayerStats.Defend);
    }
    private void SetStatUI(StatusType type, float value, string format = "{0}")
    {
        StatUIEntry entry = statusUIList.FirstOrDefault(e => e.statusType == type);
        if (entry == null || entry.statusAmount == null) return;

        float baseValue = currentPlayerStats.GetBase(type);
        float bonus = currentPlayerStats.GetBonus(type);

        string text = string.Format(format, baseValue.ToString("0.##"));
        if (bonus != 0f)
        {
            text += (bonus > 0f ? " + " : " - ") + string.Format(format, Mathf.Abs(bonus).ToString("0.##"));
        }

        entry.statusAmount.text = text;
    }

    private void OnEnable()
    {
        if (currentPlayerStats == null) return;

        currentPlayerStats.OnStatusUpdated += UpdateTextStatusAmount;
        UpdateTextStatusAmount();
    }

    private void OnDisable()
    {
        if (currentPlayerStats != null)
            currentPlayerStats.OnStatusUpdated -= UpdateTextStatusAmount;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        bool isActive = statusBox.activeSelf;
        statusBox.SetActive(!isActive);
    }
}
