using System.Linq;
using Player.Input;
using UnityEngine;

public class PlayerAttack : MonoBehaviour, IActionGate
{
    [Header("References")]
    public playerControl playerController;
    public Equipment equipment;
    public WeaponAttack[] weaponAttacks;

    [Header("Runtime Status")]
    public bool CanAct { get; set; } = true;
    public bool IsBusy => weaponAttacks.Any(a => a.IsBusy);

    private void Update()
    {
        if (!CanAct || IsBusy) return;

        if (userInput.instance.attackLeftInput) PerformAttack(Hand.Left);
        else if (userInput.instance.attackRightInput) PerformAttack(Hand.Right);
    }

    private void PerformAttack(Hand hand)
    {
        weaponsData weapon = equipment.GetWeapon(hand);
        if (weapon == null) return;

        WeaponAttack attack = weaponAttacks.FirstOrDefault(a => a.weaponType == weapon.weaponType);
        if (attack == null) return;

        playerController.FaceAimDirection();
        attack.Attack(weapon, weapon.elementType);
    }
}
