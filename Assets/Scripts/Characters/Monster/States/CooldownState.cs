using UnityEngine;

public class CooldownState : State
{
    public Monster monsterCore;

    public override bool CanEnter()
        => monsterCore != null && monsterCore.combat != null
           && Time.time < monsterCore.combat.cooldownUntil; // ยังอยู่ในช่วงคูลดาวน์หลังยิงครบ burst

    public override void Enter()
    {
        if (rb != null) rb.linearVelocity = Vector2.zero; // หยุดนิ่ง
    }

    public override void Do()
    {
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    public override void Exit() { }
}
