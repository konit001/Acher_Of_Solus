using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Player.Input;
using UnityEngine;

public class SkillCaster : MonoBehaviour
{
    [Header("References")]
    public Equipment equipment;
    public Upgrade upgrade;
    public PlayerDamage playerDamage;
    public PlayerAttack playerAttack;
    public playerControl playerController;
    [UnityEngine.Serialization.FormerlySerializedAs("enemyLayers")]
    public LayerMask monsterLayers;

    [Header("Wave")]
    public Transform attackPoint;
    public float spreadAngle = 10f;
    [Header("Explosion")]

    private float[] cooldown = new float[2];
    private float[] cooldownTotal = new float[2];
    private Vector3 SpawnPoint => attackPoint != null ? attackPoint.position : transform.position;

    void Update()
    {
        UpdateCooldown(Hand.Left);
        UpdateCooldown(Hand.Right);

        if (MenuPanelController.instance.IsPanelOpen) return;
        if (!playerAttack.CanAct || playerAttack.IsBusy) return;

        if (userInput.instance.skillLeftInput) TryCast(Hand.Left);
        else if (userInput.instance.skillRightInput) TryCast(Hand.Right);
    }

    //  Update Cooldawn after using Skill
    private void UpdateCooldown(Hand hand)
    {
        int i = (int)hand;
        cooldown[i] = Mathf.Max(0f, cooldown[i] - Time.deltaTime);

        SkillSocket socket = equipment._SkillSlot.FirstOrDefault(s => s.hand == hand);
        if (socket != null && socket.hudSlot != null)
        {
            socket.hudSlot.SetCooldown(cooldown[i], cooldownTotal[i]);
        }
    }

    // Check a Skill 
    private void TryCast(Hand hand)
    {
        if (cooldown[(int)hand] > 0f) return;

        weaponsData weapon = equipment.GetWeapon(hand);
        if (weapon == null || weapon.skill == null) return;

        SkillStage stage = weapon.skill.GetStage(upgrade.GetLevel(weapon));
        if (stage == null) return;

        Vector2 direction = GetCursorDirection();
        if (Mathf.Abs(direction.x) > 0.01f) playerController.SetFacing(direction.x > 0f);
        Cast(weapon.skill, stage, direction);

        cooldown[(int)hand] = stage.cooldown;
        cooldownTotal[(int)hand] = stage.cooldown;
    }

    // Call to use Skill
    private void Cast(SkillData skill, SkillStage stage, Vector2 direction)
    {
        audioManager.Instance?.PlayeSFX(skill.castSfx);

        if (skill.castEffectPrefab != null)
        {
            Instantiate(skill.castEffectPrefab, transform.position, Quaternion.identity, transform);
        }

        switch (skill.skillType)
        {
            case SkillType.Wave: CastWave(skill, stage, direction); break;
            case SkillType.Area: StartCoroutine(AreaRoutine(skill, stage)); break;
            case SkillType.Explosion: break;
        }
    }
    private Vector2 GetCursorDirection()
    {
        Camera cam = playerController.mainCamera;
        if (cam == null) return playerController.aimDirection;

        Vector3 origin = SpawnPoint;
        Vector3 screen = userInput.instance.lookInput;
        screen.z = cam.WorldToScreenPoint(origin).z;
        Vector2 direction = cam.ScreenToWorldPoint(screen) - origin;

        return direction.sqrMagnitude > 0.0001f ? direction.normalized : playerController.aimDirection;
    }

    // Wave Skill
    private void CastWave(SkillData skill, SkillStage stage, Vector2 direction)
    {
        Wave wave = skill.wave;
        if (wave.projectilePrefab == null) return;

        int count = Mathf.Max(1, wave.count);
        float baseAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Vector3 spawn = SpawnPoint;
        for (int i = 0; i < count; i++)
        {
            float angle = baseAngle + (i - (count - 1) / 2f) * spreadAngle;
            GameObject bullet = ObjectPooling.Instance.SpawnFromPool(wave.projectilePrefab, spawn, Quaternion.Euler(0f, 0f, angle));

            Projectile projectile = bullet != null ? bullet.GetComponent<Projectile>() : null;
            if (projectile == null) continue;

            projectile.Setup(wave.speed, wave.lifeTime, wave.targetLayers, hit =>
            {
                MonsterHealth monster = hit.GetComponentInParent<MonsterHealth>();
                if (monster != null) Damage(monster, skill, stage, hit.transform.position);
            });
        }
    }

    // Area Skill
    private IEnumerator AreaRoutine(SkillData skill, SkillStage stage)
    {
        Area area = skill.area;
        Vector2 center = transform.position;
        float tick = Mathf.Max(area.tickInterval, 0.1f);

        for (float i = 0f; i < area.duration; i += tick)
        {
            DamageInCircle(center, area.radius, skill, stage, 0f);
            yield return new WaitForSeconds(tick);
        }
    }

    private void DamageInCircle(Vector2 center, float radius, SkillData skill, SkillStage stage, float knockback)
    {
        HashSet<MonsterHealth> hitAlready = new HashSet<MonsterHealth>();

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, radius, monsterLayers))
        {
            MonsterHealth monster = hit.GetComponentInParent<MonsterHealth>();
            if (monster == null || !hitAlready.Add(monster)) continue;

            Damage(monster, skill, stage, hit.transform.position);

            Rigidbody2D body = hit.GetComponentInParent<Rigidbody2D>();
            if (knockback > 0f && body != null)
            {
                body.AddForce(((Vector2)hit.transform.position - center).normalized * knockback, ForceMode2D.Impulse);
            }
        }
    }

    private void Damage(MonsterHealth monster, SkillData skill, SkillStage stage, Vector3 hitPosition)
    {
        playerDamage.DealDamage(monster, skill.elementType, stage.damageMultiplier, skill.baseDamage);
        audioManager.Instance?.PlayeSFX(skill.hitSfx);

        if (skill.hitEffectPrefab != null)
        {
            Destroy(Instantiate(skill.hitEffectPrefab, hitPosition, Quaternion.identity), 0.5f);
        }
    }
}