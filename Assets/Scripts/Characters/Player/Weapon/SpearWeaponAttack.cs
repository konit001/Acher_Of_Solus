using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpearWeaponAttack : WeaponAttack
{
    [Header("References")]
    public BoxCollider2D attackHitbox;
    public LayerMask enemyLayers;
    public PlayerDamage playerDamage;

    private ElementType currentElement;

    private ContactFilter2D enemyFilter;
    private List<Collider2D> overlapResults = new List<Collider2D>();
    private HashSet<EnemyHealth> hitAlready = new HashSet<EnemyHealth>();

    private void Awake()
    {
        enemyFilter = new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = enemyLayers,
            useTriggers = true
        };
    }

    private void OnDrawGizmosSelected()
    {
        if (attackHitbox == null) return;

        Gizmos.color = Color.red;
        Gizmos.matrix = attackHitbox.transform.localToWorldMatrix;
        Gizmos.DrawWireCube(attackHitbox.offset, attackHitbox.size);
        Gizmos.matrix = Matrix4x4.identity;
    }

    public override void Attack(weaponsData weapon, ElementType element)
    {
        currentElement = element;
        StartCoroutine(AttackRoutine(PlayerStateMachine.instance.SpearAttackState));
    }

    public void TriggerDamage()
    {
        if (attackHitbox == null) return;

        Physics2D.SyncTransforms();

        hitAlready.Clear();
        overlapResults.Clear();

        int hitCount = attackHitbox.Overlap(enemyFilter, overlapResults);

        for (int i = 0; i < hitCount; i++)
        {
            EnemyHealth hitEnemyHealth = overlapResults[i].GetComponentInParent<EnemyHealth>();

            if (hitEnemyHealth != null && hitAlready.Add(hitEnemyHealth))
            {
                playerDamage.DealDamage(hitEnemyHealth, currentElement, 0.25f);
            }
        }
    }

    private IEnumerator AttackRoutine(State attackState)
    {
        IsBusy = true;

        yield return null;
        yield return new WaitUntil(() => attackState.IsComplete);

        IsBusy = false;
    }
}
