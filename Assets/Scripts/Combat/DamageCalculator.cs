using System.Collections;
using UnityEngine;
using UnityEngine.UI;
public struct AttackStats
{
    public float attack;
    public float elementalBonus;
    public float critRate;
    public float critDamage;
    public float luck;
    public ElementType element;
}
public struct DefenseStats
{
    public float defend;
    public float resistanceDamage;
    public float elementalResistance;
    public float critDamageResistance;
    public ElementType element;

}

public struct DamageResult
{
    public float finalDamage;
    public bool isCrit;
    public ElementType element;
    public float luck;
}

public static class DamageCalculator
{
    public static DamageResult Calculate(in AttackStats a, in DefenseStats d, float multiple, ElementalManager e = null)
    {
        float damage = a.attack * (1f + a.elementalBonus / 100f);

        bool isCrit = Random.Range(0f, 100f) <= Mathf.Clamp(a.critRate, 0f, 100f);
        if (isCrit) damage *= (1f + a.critDamage / 100f) * 1.25f;
        float defend = d.defend * (d.resistanceDamage / 100f);
        float elementalMult = 1f - d.elementalResistance / 100f;
        float critResist = isCrit ? (1f - d.critDamageResistance / 100f) : 1f;

        float elementalEffectiveness = e != null ? e.GetMultiplier(a.element, d.element) : 1f;

        float total = Mathf.Max((damage * critResist - defend) * elementalMult * elementalEffectiveness, 0f);

        return new DamageResult
        {
            finalDamage = total * multiple,
            isCrit = isCrit,
            element = a.element,
            luck = a.luck
        };
    }
}