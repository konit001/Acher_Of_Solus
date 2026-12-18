using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpearWeaponAttack : WeaponAttack
{
    [Header("References")]
    public BoxCollider2D attackHitbox;
    [UnityEngine.Serialization.FormerlySerializedAs("enemyLayers")]
    public LayerMask monsterLayers;
    public PlayerDamage playerDamage;

    private ElementType currentElement;

    private ContactFilter2D monsterFilter;
    private List<Collider2D> overlapResults = new List<Collider2D>();
    private HashSet<MonsterHealth> hitAlready = new HashSet<MonsterHealth>();

    private void Awake()
    {
        monsterFilter = new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = monsterLayers,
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

        int hitCount = attackHitbox.Overlap(monsterFilter, overlapResults);

        for (int i = 0; i < hitCount; i++)
        {
            MonsterHealth hitMonsterHealth = overlapResults[i].GetComponentInParent<MonsterHealth>();

            if (hitMonsterHealth != null && hitAlready.Add(hitMonsterHealth))
            {
                playerDamage.DealDamage(hitMonsterHealth, currentElement, 0.25f);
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
