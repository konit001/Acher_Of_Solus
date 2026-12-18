using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class lootItem
{
    public BaseItemData itemData;
    public GameObject dropPrefab;
    [Range(0f, 100f)] public int dropChance;
    [Range(1f,50f)] public int dropAmount;
}

public class MonsterHealth : CharacterHealth
{
    [UnityEngine.Serialization.FormerlySerializedAs("enemy")]
    public MonsterStatus monster;
    public GameObject HpBarPrefab;

    [Header("Boss UI")]
    public TMP_Text bossNameText;

    [Header("Loot Drop")]
    public List<lootItem> lootTable = new List<lootItem>();

    protected override void Start()
    {
        maxHealth = monster.maxHealth;
        base.Start();

        if (monster.isBoss)
        {
            HpBarPrefab.SetActive(false);
            if (bossNameText != null) bossNameText.text = monster.characterName;
        }
    }

    protected override void Update()
    {
        showHealthBar();
        base.Update();
    }


    void showHealthBar()
    {
        if (currentHp < monster.maxHealth)
        {
            HpBarPrefab.SetActive(true);
        }
    }

    public void TakeDamage(float damage, Color popupColor, bool isCrit)
    {
        GetComponent<MonsterAggro>().Provoke();
        base.TakeDamage(damage);
        DamagePopUp.Create((int)damage, transform.position + Vector3.up, popupColor, isCrit);
    }
    public void TakeDamage(float damage, Color popupColor)
    {
        TakeDamage(damage, popupColor, false);
    }

    public override void TakeDamage(float damage)
    {
        TakeDamage(damage, Color.white, false);
    }

    protected override void Die()
    {
        if (monster.isBoss)
        {
            HpBarPrefab.SetActive(false);
            gameObject.SetActive(false);
        }
        else
        {
            base.Die();
        }

        GiveExp(monster.ExpReward);
        CursorManager.instance.SetMode(MouseChange.Normal);
        foreach (lootItem item in lootTable)
        {
            if (Random.Range(0f, 100f) <= item.dropChance)
            {
                for (int i = 0; i < item.dropAmount; i++)
                {
                    Instantiate(item.dropPrefab, transform.position, Quaternion.identity);
                }
            }
        }
    }

    public void GiveExp(int amount)
    {
        LevelSystem.instance.GetExp(amount);
    }
}
