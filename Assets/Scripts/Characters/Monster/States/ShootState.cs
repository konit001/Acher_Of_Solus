using UnityEngine;

public class ShootState : State
{
    public AnimationClip shootAnim;
    public AudioClip shootSfx;
    public MonsterAggro aggro;

    [Header("Burst Fire")]
    public int shotsPerBurst = 3;
    public float cooldownDuration = 2f;

    [Header("Combat & Shooting")]
    public Transform firePoint;
    public GameObject monsterBulletPrefab;
    public float fireInterval = 1.5f;
    public float bulletSpeed = 10f;
    public float bulletLifetime = 3f;
    private float fireTimer;

    public Monster monsterCore;
    private int shotsFired;

    [Header("Rest")]
    public AnimationClip RestAnim;
    public float restTime = 0.5f;
    public float restTimer;

    [Header("Prepare")]
    public AnimationClip PrepareAnim;
    public float PrepareTime = 0.6f;
    public float prepareTimer;

    [Header("Runtime State")]
    public bool isRest;
    public bool isWait;
    public bool isAttack;

    public override bool CanEnter()
        => monsterCore != null && monsterCore.combat != null
           && aggro != null && aggro.playerRb != null
           && Time.time >= monsterCore.combat.cooldownUntil;

    public override void Enter()
    {
        shotsFired = 0;
        fireTimer = 0f;
        restTimer = restTime;
        prepareTimer = PrepareTime;
        isRest = true;
        isWait = false;
        isAttack = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (RestAnim != null && animator != null)
        {
            animator.Play(RestAnim.name);
        }
    }

    public override void Do()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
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

        if (isRest)
        {
            if (!monsterCore.combat.canAct) return;

            restTimer -= Time.deltaTime;
            if (restTimer > 0f) return;

            if (PrepareAnim != null && animator != null) animator.Play(PrepareAnim.name);
            isRest = false;
            isWait = true;
        }

        if (isWait)
        {
            if (!monsterCore.combat.canAct) return;

            prepareTimer -= Time.deltaTime;
            if (prepareTimer > 0f) return;

            if (shootAnim != null && animator != null) animator.Play(shootAnim.name);
            fireTimer = fireInterval;
            isWait = false;
            isAttack = true;
        }

        if (shotsFired >= shotsPerBurst)
        {
            monsterCore.combat.cooldownUntil = Time.time + cooldownDuration;
            IsComplete = true;
            return;
        }

        if (monsterCore != null && monsterCore.combat != null && ExecuteShoot())
        {
            shotsFired++;
        }
    }

    public override void Exit()
    {
        isRest = false;
        isWait = false;
        isAttack = false;
    }

    private bool ExecuteShoot()
    {
        if (!monsterCore.combat.canAct) return false;

        fireTimer += Time.deltaTime;

        if (fireTimer >= fireInterval)
        {
            fireTimer = 0f;
            ShootAtPlayer();
            return true;
        }

        return false;
    }

    private void ShootAtPlayer()
    {
        if (monsterBulletPrefab == null || firePoint == null) return;

        if (aggro == null || aggro.playerRb == null) return;

        Vector2 direction = ((Vector3)aggro.playerRb.position - firePoint.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rot = Quaternion.Euler(0f, 0f, angle);

        GameObject bulletObj = ObjectPooling.Instance.SpawnFromPool(monsterBulletPrefab, firePoint.position, rot);
        if (bulletObj == null) return;

        Projectile bulletScript = bulletObj.GetComponent<Projectile>();
        if (bulletScript == null) return;

        bulletScript.Setup(bulletSpeed, bulletLifetime, monsterCore.combat.playerLayer, (hitCollider) =>
        {
            PlayerHealth playerHealth = hitCollider.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
            {
                monsterCore.combat.DealDamage(playerHealth);
            }
        });

        audioManager.Instance?.PlayeSFX(shootSfx);
    }
}