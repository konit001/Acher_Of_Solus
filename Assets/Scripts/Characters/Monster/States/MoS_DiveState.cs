using UnityEngine;

public class MoS_DiveState : State
{
    [Header("References")]
    public Monster monsterCore;
    public Rigidbody2D MonsterRb;
    public MonsterAggro aggro;
    private float OriginGravity;

    [Header("Player Layer")]
    public LayerMask player;

    [Header("Dive")]
    public float diveHeight = 12f;
    public int diveCount = 1;

    [Header("Timing")]
    public float aimSpeed = 10f;
    public float maxAimTime = 1.5f;
    public float windUpTime = 0.6f;
    public float chargeTime = 0.8f;
    public float restAfter = 2f;
    public float aimTimer;
    public float windTimer;
    public float chargeTimer;

    [Header("Runtime State")]
    public bool isAim;
    public bool isWind;
    public bool isCharge;

    [Header("Animation")]
    public AnimationClip WindAnim;
    public AnimationClip ChargeAnim;

    [Header("SFX")]
    public AudioClip windSfx, chargeSfx, landSfx;

    [Header("Hit")]
    public Collider2D bodyCollider;
    public float groundRadius;

    public LayerMask groundLayer;

    [Header("Gravity")]
    public float FallGravity = 10f;
    public float gravityBlendSpeed = 3f;

    private int divesDone;
    private bool hasHit;

    public override bool CanEnter() => aggro.playerRb != null && Time.time >= monsterCore.combat.cooldownUntil;

    private bool Ground()
    {
        return Physics2D.OverlapCircle(this.transform.position, groundRadius, groundLayer);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, groundRadius);
    }
    public override void Enter()
    {
        divesDone = 0;
        isAim = true;
        isWind = false;
        isCharge = false;
        aimTimer = maxAimTime;
        windTimer = windUpTime;
        chargeTimer = chargeTime;
        OriginGravity = MonsterRb.gravityScale; 
        if (animator != null && WindAnim != null) animator.Play(WindAnim.name);
        audioManager.Instance?.PlayeSFX(windSfx);

    }

    public override void Do()
    {
        if (aggro.playerRb == null)
        {
            MonsterRb.linearVelocity = Vector2.zero;
            IsComplete = true;   // ไม่มีผู้เล่นให้เล็งแล้ว จบท่าให้บอสเลือกท่าใหม่
            return;
        }

        if ((isAim || isWind) && monsterCore.combat.canAct)
        {
            float toPlayerX = aggro.playerRb.position.x - monsterCore.transform.position.x;
            bool playerIsRight = toPlayerX > 0f;

            if (Mathf.Abs(toPlayerX) > 0.1f && playerIsRight != monsterCore.isFacingRight)
            {
                monsterCore.flip();
            }
        }

        if (isAim)
        {
            MonsterRb.linearVelocity = (aggro.playerRb.position + Vector2.up * diveHeight - MonsterRb.position) * aimSpeed;
            aimTimer -= Time.deltaTime;
            MonsterRb.excludeLayers |= player;

            if (aimTimer <= 0)
            {
                isAim = false;
                isWind = true;
                isCharge = false;
            }

        }
        else if (isWind)
        {
            MonsterRb.linearVelocity = Vector2.zero;
            windTimer -= Time.deltaTime;

            if (windTimer <= 0)
            {
                if (animator != null && ChargeAnim != null) animator.Play(ChargeAnim.name);
                audioManager.Instance?.PlayeSFX(chargeSfx);
                hasHit = false;
                chargeTimer = chargeTime;
                isAim = false;
                isWind = false;
                isCharge = true;
            }
        }
        else if (isCharge)
        {
            MonsterRb.gravityScale = Mathf.Lerp(MonsterRb.gravityScale, FallGravity, gravityBlendSpeed * Time.deltaTime);
            chargeTimer -= Time.deltaTime;

            if (!hasHit && bodyCollider != null)
            {
                Bounds body = bodyCollider.bounds;
                Collider2D target = Physics2D.OverlapBox(body.center, body.size, 0f, player);
                PlayerHealth playerHealth = target != null ? target.GetComponentInParent<PlayerHealth>() : null;

                if (playerHealth != null)
                {
                    monsterCore.combat.DealDamage(playerHealth);
                    hasHit = true;
                }
            }

            if (Ground() && chargeTimer <= 0)
            {
                MonsterRb.excludeLayers &= ~player;
                MonsterRb.gravityScale = OriginGravity;
                MonsterRb.linearVelocity = Vector2.zero;
                audioManager.Instance?.PlayeSFX(landSfx);
                divesDone++;
                aimTimer = maxAimTime;
                windTimer = windUpTime;
                isAim = true;
                isWind = false;
                isCharge = false;
            }

            if (divesDone >= diveCount)
            {
                monsterCore.combat.cooldownUntil = Time.time + restAfter;
                IsComplete = true;
            }
        }
    }

    public override void Exit()
    {
        MonsterRb.linearVelocity = Vector2.zero;
        MonsterRb.excludeLayers &= ~player;
        MonsterRb.gravityScale = OriginGravity;
        isAim = true;
        isWind = false;
        isCharge = false;
    }

}
