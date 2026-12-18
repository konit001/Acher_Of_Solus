using UnityEngine;

[CreateAssetMenu(fileName = "New Melee Weapon", menuName = "ItemData/Weapon/Melee")]
public class MeleeWeaponData : weaponsData
{
    [Header("Melee Status")]
    public float MeleeAttack;
    public float attackCooldown = 1f;

}
