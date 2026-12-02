using System.Collections;
using UnityEngine;

public class GunWeaponAttack : WeaponAttack
{
    [Header("References")]
    public Transform attackPoint;
    public LayerMask enemyLayers;
    public playerControl playerController;
    public PlayerDamage playerDamage;
    
    public int ShotCount { get; private set; }

    public override void Attack(weaponsData weapon, ElementType element)
    {
        RangedWeaponData gunData = weapon as RangedWeaponData;
        ShotCount++;
        
        if (gunData == null || gunData.bulletPrefab == null) return;

        Vector2 aimDir = playerController.aimDirection;
        float aimAngle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
        Quaternion bulletRotation = Quaternion.Euler(0f, 0f, aimAngle);

        GameObject bulletObj = ObjectPooling.Instance.SpawnFromPool(gunData.bulletPrefab, attackPoint.position, bulletRotation);

        if (bulletObj != null)
        {
            Projectile bulletScript = bulletObj.GetComponent<Projectile>();
            if (bulletScript != null)
            {
                bulletScript.Setup(gunData.bulletSpeed, gunData.bulletlifetime, enemyLayers, (hitCollider) =>
                {
                    EnemyHealth enemy = hitCollider.GetComponentInParent<EnemyHealth>();
                    if (enemy != null) playerDamage.DealDamage(enemy, element, 0.1f);   // element เก็บค่า ณ ตอนยิง กันโดนทับด้วยการกดครั้งถัดไป
                });
            }
        }

        StartCoroutine(CooldownRoutine(gunData.fireRate));
    }

    private IEnumerator CooldownRoutine(float fireRate)
    {
        IsBusy = true;

        yield return new WaitForSeconds(1f / fireRate);

        IsBusy = false;
    }
}
