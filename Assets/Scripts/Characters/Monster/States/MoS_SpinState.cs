#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class MoS_SpinState : State
{
    [Header("References")]
    public Monster monsterCore;
    public Rigidbody2D MonsterRb;
    public MonsterAggro aggro;
    private float OriginGravity;

    [Header("Player Layer")]
    public LayerMask player;

    [Header("Movement")]
    public float moveSpeed;
    public float trackSpeed = 4f;
    public Vector2 AttackLine;

    [Header("Timing")]
    public float PrepareTime;
    public float prepareTimer;
    public float restTime;
    public float restTimer;
    public float restAfter = 2f;

    [Header("Gravity")]
    public float restGravity = 10f;        
    public float gravityBlendSpeed = 3f;   

    [Header("Damage")]
    public Collider2D bodyCollider;   
    private bool hasHit;             

    [Header("Animation")]
    public AnimationClip PrepareAnim;
    public AnimationClip AttackAnim;

    [Header("SFX")]
    public AudioClip prepareSfx, attackSfx;

    [Header("Runtime State")]
    public bool isRest;
    public bool isWait;
    public bool isAttack;


    public override bool CanEnter() => aggro.playerRb != null && Time.time >= monsterCore.combat.cooldownUntil;


    private void SameYPos()
    {
        float nextY = Mathf.MoveTowards(monsterCore.transform.position.y, aggro.playerRb.transform.position.y, trackSpeed * Time.deltaTime);
        monsterCore.transform.position = new Vector3(monsterCore.transform.position.x, nextY, monsterCore.transform.position.z);
    }
    private void Update() // maybe in state // Track -> Move Y Pos -> attack 
    {
        if (aggro.playerRb != null && !isAttack && !isRest)
        {
            SameYPos();
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.gray;
        float originPoint = Application.isPlaying ? monsterCore.startPoint : monsterCore.transform.position.x;
        Vector3 leftPos = new Vector3(originPoint - AttackLine.x, monsterCore.transform.position.y, monsterCore.transform.position.z);
        Vector3 rightPos = new Vector3(originPoint + AttackLine.y, monsterCore.transform.position.y, monsterCore.transform.position.z);
        Handles.DrawLine(leftPos, rightPos, 2f);
        Gizmos.DrawLine(leftPos + Vector3.up * 0.5f, leftPos + Vector3.down * 0.5f);
        Gizmos.DrawLine(rightPos + Vector3.up * 0.5f, rightPos + Vector3.down * 0.5f);
    }
#endif
    public override void Enter()
    {
        prepareTimer = PrepareTime;
        restTimer = restTime;
        OriginGravity = MonsterRb.gravityScale;
        isRest = true;
        isWait = false;
        isAttack = false;
    }
    public override void Do()
    {
        if (isAttack)
        {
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

            float leftLimit = monsterCore.startPoint - AttackLine.x;
            float rightLimit = monsterCore.startPoint + AttackLine.y;
            bool reachedEnd = monsterCore.isFacingRight ? monsterCore.transform.position.x >= rightLimit : monsterCore.transform.position.x <= leftLimit;

            if (reachedEnd)
            {
                MonsterRb.linearVelocity = Vector2.zero;
                monsterCore.flip();
                monsterCore.combat.cooldownUntil = Time.time + restAfter;
                IsComplete = true;
            }
            return;
        }

        if (monsterCore.combat.canAct && aggro.playerRb != null)
        {
            float toPlayerX = aggro.playerRb.position.x - monsterCore.transform.position.x;
            bool playerIsRight = toPlayerX > 0f;

            if (Mathf.Abs(toPlayerX) > 0.1f && playerIsRight != monsterCore.isFacingRight)
            {
                monsterCore.flip();
            }
        }

        // Rest
        if (!isRest && !isWait && !isAttack && restTimer != 0)
        {
            if (animator != null && PrepareAnim != null) animator.Play(PrepareAnim.name);
            isRest = true;
            isWait = false;
            isAttack = false;
        }
        restTimer -= Time.deltaTime;

        float blend = gravityBlendSpeed * Time.deltaTime;
        float targetGravity = restTimer > 0 ? restGravity : OriginGravity;
        MonsterRb.gravityScale = Mathf.Lerp(MonsterRb.gravityScale, targetGravity, blend);
        if (restTimer <= 0) MonsterRb.linearVelocity = Vector2.Lerp(MonsterRb.linearVelocity, Vector2.zero, blend);

        // Wait
        if (!isWait && prepareTimer > 0 && restTimer <= 0 )
        {
            if (animator != null && PrepareAnim != null) animator.Play(PrepareAnim.name);
            MonsterRb.excludeLayers |= player;
            audioManager.Instance?.PlayeSFX(prepareSfx);

            isRest = false;
            isWait = true;
            isAttack = false;
        }
        if (restTimer <= 0) prepareTimer -= Time.deltaTime;

        //Attack
        if (prepareTimer <= 0 && restTimer <= 0)
        {
            if (animator != null && AttackAnim != null) animator.Play(AttackAnim.name);
            audioManager.Instance?.PlayeSFX(attackSfx);

            float directionX = monsterCore.isFacingRight ? 1f : -1f;
            float directionY = 0f;

            Vector2 attackDirection = new Vector2(directionX, directionY).normalized;
            MonsterRb.linearVelocity = attackDirection * moveSpeed;
            MonsterRb.constraints |= RigidbodyConstraints2D.FreezePositionY;
            hasHit = false;
            isRest = false;
            isWait = false;
            isAttack = true;
        }
    }

    public override void Exit()
    {
        MonsterRb.linearVelocity = Vector2.zero;
        MonsterRb.constraints &= ~RigidbodyConstraints2D.FreezePositionY;
        MonsterRb.excludeLayers &= ~player;
        MonsterRb.gravityScale = OriginGravity;
        isRest = true;
        isWait = false;
        isAttack = false;
    }
}
