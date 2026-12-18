using UnityEngine;

public class MonsterCombat : MonoBehaviour, IActionGate
{
    [UnityEngine.Serialization.FormerlySerializedAs("enemy")]
    public MonsterStatus monster;
    [UnityEngine.Serialization.FormerlySerializedAs("enemyHpbar")]
    public GameObject monsterHpbar;
    public bool isAttacking;
    public bool isAttacked;
    public bool canAct = true;

    bool IActionGate.CanAct
    {
        get => canAct;
        set => canAct = value;
    }

    public LayerMask playerLayer;   // ใช้โดย ShootState / MoS_DiveState (ไม่ใช่ detect)

    [Header("Burst Cooldown")]
    public float cooldownUntil; // Time.time ที่จะยิงชุดใหม่ได้ (0 = ยิงได้ทันที)

    public void DealDamage(PlayerHealth target)
    {
        DamageResult result = DamageCalculator.Calculate(BuildAttackStats(), BuildDefenseStats(target), 1f);

        target.knockBackFrom = transform.position;
        target.TakeDamage(Mathf.Max(result.finalDamage, 1f));   // ศัตรูตีผู้เล่นขั้นต่ำ 1 เหมือนเดิม

        if (target.IsAlive)
        {
            StatusEffectManager.Instance?.TryApplyOnHit(target.gameObject, result.element, result.luck);
        }
    }

    // สเตตัสโจมตีมาจาก MonsterStatus ตรง ๆ ธาตุก็ของศัตรูตัวนี้
    private AttackStats BuildAttackStats()
    {
        return new AttackStats
        {
            attack = monster.baseAttack,
            elementalBonus = monster.ElementalBonus,
            critRate = monster.CritRate,
            critDamage = monster.CritDamage,
            luck = monster.Luck,
            element = monster.elementType
        };
    }

    // ผู้เล่นยังไม่มีค่าต้านธาตุ/ต้านคริในสูตรฝั่งนี้ (เหมือนเดิม) จึงปล่อยเป็น 0
    private DefenseStats BuildDefenseStats(PlayerHealth target)
    {
        return new DefenseStats
        {
            defend = target.playerStats.Defend,
            resistanceDamage = target.playerStats.ResistanceDamage,
        };
    }
}
