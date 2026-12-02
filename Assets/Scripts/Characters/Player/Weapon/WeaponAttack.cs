using UnityEngine;

public abstract class WeaponAttack : MonoBehaviour
{
    public WeaponsType weaponType;
    public bool IsBusy { get; protected set; }

    public abstract void Attack(weaponsData weapon, ElementType element);
}
