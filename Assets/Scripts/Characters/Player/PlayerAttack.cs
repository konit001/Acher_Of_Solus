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

    private float[] cooldown = new float[2];    
    private float[] cooldownTotal = new float[2];   

    private void Update()
    {
        foreach (WeaponSocket socket in equipment._WeaponSlot)
        {
            int i = (int)socket.hand;
            cooldown[i] = Mathf.Max(0f, cooldown[i] - Time.deltaTime);

            if (socket.hudSlot != null)
                socket.hudSlot.SetCooldown(cooldown[i], cooldownTotal[i]);
        }


        if (!CanAct || IsBusy) return;
        if (userInput.instance.attackLeftInput && cooldown[(int)Hand.Left] <= 0f) PerformAttack(Hand.Left);
        else if (userInput.instance.attackRightInput && cooldown[(int)Hand.Right] <= 0f) PerformAttack(Hand.Right);
    }

    private void PerformAttack(Hand hand)
    {
        weaponsData weapon = equipment.GetWeapon(hand);
        if (weapon == null) return;

        WeaponAttack attack = weaponAttacks.FirstOrDefault(a => a.weaponType == weapon.weaponType);
        if (attack == null) return;

        playerController.FaceAimDirection();
        attack.Attack(weapon, weapon.elementType);
        audioManager.Instance?.PlayeSFX(weapon.attackSfx);

        float duration = 0f;
        if (weapon is RangedWeaponData gun) duration = gun.fireRate;
        else if (weapon is MeleeWeaponData melee) duration = melee.attackCooldown;

        cooldown[(int)hand] = duration;
        cooldownTotal[(int)hand] = duration;
    }
}
