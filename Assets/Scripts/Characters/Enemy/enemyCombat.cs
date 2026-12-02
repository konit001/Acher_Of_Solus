using UnityEngine;

public class enemyCombat : MonoBehaviour, IActionGate
{
    public enemyStatus enemy;
    public GameObject enemyHpbar;
    public bool isAttacking;
    public bool isAttacked;
    public bool canAct = true;

    bool IActionGate.CanAct
    {
        get => canAct;
        set => canAct = value;
    }

    [Header("detect")]
    public GameObject detectCheck;
    public bool detectPlayer;
    public float detectRadius;
    public LayerMask playerLayer;

    [Header("Combat & Shooting")]
    public Transform firePoint;
    public GameObject enemyBulletPrefab;
    public float fireInterval = 1.5f;
    protected float fireTimer;

    [Header("Burst Cooldown")]
    public float cooldownUntil; // Time.time ที่จะยิงชุดใหม่ได้ (0 = ยิงได้ทันที)

    public bool DetectPlayer()
    {
        return detectPlayer = Physics2D.OverlapCircle(detectCheck.transform.position, detectRadius, playerLayer);
    }

    // คืนค่า true เฉพาะเฟรมที่ยิงจริง (fireTimer สะสมครบ fireInterval) เพื่อให้ผู้เรียก (เช่น ShootState) นับจำนวนนัดที่ยิงได้จริง
    public bool ExecuteShoot()
    {
        if (!canAct) return false;

        fireTimer += Time.deltaTime;

        if (fireTimer >= fireInterval)
        {
            fireTimer = 0f;
            ShootAtPlayer();
            return true;
        }

        return false;
    }

    void ShootAtPlayer()
    {
        if (enemyBulletPrefab == null || firePoint == null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Vector2 direction = (player.transform.position - firePoint.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rot = Quaternion.Euler(0f, 0f, angle);

            // ✅ โยน enemyBulletPrefab เข้าไปตรงๆ!
            GameObject bulletObj = ObjectPooling.Instance.SpawnFromPool(enemyBulletPrefab, firePoint.position, rot);

            if (bulletObj != null)
            {
                Projectile bulletScript = bulletObj.GetComponent<Projectile>();
                if (bulletScript != null)
                {
                    bulletScript.Setup(10f, 3f, playerLayer, (hitCollider) =>
                    {
                        PlayerHealth playerHealth = hitCollider.GetComponentInParent<PlayerHealth>();
                        if (playerHealth != null)
                        {
                            DealDamage(playerHealth);
                        }
                    });
                }
            }
        }
    }

    public void DealDamage(PlayerHealth target)
    {
        DamageResult result = DamageCalculator.Calculate(BuildAttackStats(), BuildDefenseStats(target), 1f);

        target.TakeDamage(Mathf.Max(result.finalDamage, 1f));   // ศัตรูตีผู้เล่นขั้นต่ำ 1 เหมือนเดิม

        if (target.IsAlive)
        {
            StatusEffectManager.Instance?.TryApplyOnHit(target.gameObject, result.element, result.luck);
        }
    }

    // สเตตัสโจมตีมาจาก enemyStatus ตรง ๆ ธาตุก็ของศัตรูตัวนี้
    private AttackStats BuildAttackStats()
    {
        return new AttackStats
        {
            attack = enemy.baseAttack,
            elementalBonus = enemy.ElementalBonus,
            critRate = enemy.CritRate,
            critDamage = enemy.CritDamage,
            luck = enemy.Luck,
            element = enemy.elementType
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

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(detectCheck.transform.position, detectRadius);
    }
}
