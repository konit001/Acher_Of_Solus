using UnityEngine;

[CreateAssetMenu(fileName = "New Ranged Weapon", menuName = "ItemData/Weapon/Ranged")]
public class RangedWeaponData : weaponsData
{
    [Header("Ranged Status")]
    public float rangedAttack;

    [Header("Buller Setting")]
    public float bulletlifetime;
    public float bulletSpeed;
    public float fireRate;

    [Space(20)]
    public GameObject bulletPrefab;
}
