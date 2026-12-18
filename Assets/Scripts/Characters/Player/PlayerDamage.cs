using UnityEngine;

// คำนวณและลงดาเมจของผู้เล่น — PlayerAttack (อาวุธ) และสกิลเรียกที่นี่ที่เดียว
public class PlayerDamage : MonoBehaviour
{
    [Header("References")]
    public playerStatus playerStats;
    public ElementalManager elementalChart;
    public Equipment equipment;
    public Upgrade upgrade;

    [Header("Weapon Blend")]
    public float weaponBlendDivisor = 1.25f;
    public float attackBlendOffset = 2f;
    public float critBlendOffset = 1.3f;

    private struct WeaponStats
    {
        public bool equipped;
        public float attack, elementalBonus, critRate, critDamage, luck;
    }

    public void DealDamage(MonsterHealth target, ElementType element, float multiple, float bonusDamage = 0f)
    {
        AttackStats attack = BuildAttackStats(element, bonusDamage);
        DamageResult result = DamageCalculator.Calculate(attack, BuildDefenseStats(target.monster), multiple, elementalChart);

        target.knockBackFrom = transform.position;
        target.TakeDamage(result.finalDamage, ElementalManager.GetElementColor(result.element), result.isCrit);

        if (target.IsAlive)
        {
            StatusEffectManager.Instance?.TryApplyOnHit(target.gameObject, result.element, result.luck);
        }
    }

    private WeaponStats ReadWeapon(weaponsData weapon)
    {
        if (weapon == null) return default;

        float level = GetLevelMultiplier(weapon);
        return new WeaponStats
        {
            equipped = true,
            attack = GetWeaponBaseAttack(weapon) * level,
            elementalBonus = weapon.ElementalBonus * level,
            critRate = weapon.CritRate * level,
            critDamage = weapon.CritDamage * level,
            luck = weapon.Luck
        };
    }

    private float Blend(float w1, float w2, float offset, bool bothEquipped)
    {
        if (!bothEquipped) return w1 + w2;
        return Mathf.Max((w1 + w2) / weaponBlendDivisor - offset, 0f);
    }

    private AttackStats BuildAttackStats(ElementType element, float bonusDamage)
    {
        WeaponStats w1 = ReadWeapon(equipment.GetWeapon(Hand.Left));
        WeaponStats w2 = ReadWeapon(equipment.GetWeapon(Hand.Right));
        bool both = w1.equipped && w2.equipped;

        AttackStats stats = new AttackStats
        {
            attack = playerStats.GetFinal(StatusType.Attack) +
                Blend(w1.attack, w2.attack, attackBlendOffset, both) + bonusDamage,
            elementalBonus = playerStats.GetFinal(StatusType.ElementalBonus) +
                Blend(w1.elementalBonus, w2.elementalBonus, 0f, both),
            critRate = playerStats.GetFinal(StatusType.CritRate) +
                Blend(w1.critRate, w2.critRate, critBlendOffset, both),
            critDamage = playerStats.GetFinal(StatusType.CritDamage) +
                Blend(w1.critDamage, w2.critDamage, critBlendOffset, both),
            luck = playerStats.GetFinal(StatusType.Luck) +
                Blend(w1.luck, w2.luck, 0f, both),
            element = element
        };

        stats.luck = Mathf.Clamp(stats.luck, 0f, 100f);
        return stats;
    }

    private DefenseStats BuildDefenseStats(MonsterStatus target)
    {
        return new DefenseStats
        {
            defend = target.Defend,
            resistanceDamage = target.ResistanceDamage,
            elementalResistance = target.ElementalResistance,
            critDamageResistance = target.CritDamageResistance,
            element = target.elementType
        };
    }

    private float GetWeaponBaseAttack(weaponsData weapon)
    {
        MeleeWeaponData melee = weapon as MeleeWeaponData;
        if (melee != null) return melee.MeleeAttack;

        RangedWeaponData ranged = weapon as RangedWeaponData;
        if (ranged != null) return ranged.rangedAttack;

        return 0f;
    }

    private float GetLevelMultiplier(weaponsData weapon)
    {
        ItemLevelData data = upgrade.GetLevelData(weapon);
        if (data == null) return 1f;

        return 1f + data.GetTotalBonusPercent(upgrade.GetLevel(weapon)) / 100f;
    }
}
