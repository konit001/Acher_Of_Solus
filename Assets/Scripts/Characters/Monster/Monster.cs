using UnityEngine;

[RequireComponent(typeof(MonsterHealth), typeof(MonsterAggro), typeof(MonsterCombat))]

public class Monster : MonoBehaviour, IMoveSpeedModifiable
{
    public Rigidbody2D rb;

    [UnityEngine.Serialization.FormerlySerializedAs("enemy")]
    public MonsterStatus monster;

    [Header("Monster Type")]
    [UnityEngine.Serialization.FormerlySerializedAs("enemyType")]
    public EntityType monsterType;

    [Header("Patrol Settings")]
    public float patrolDir = 1f;
    public bool isFacingRight = true;
    [HideInInspector] public float startPoint;
    public float moveSpeedMultiplier = 1f;

    float IMoveSpeedModifiable.MoveSpeedMultiplier
    {
        get => moveSpeedMultiplier;
        set => moveSpeedMultiplier = value;
    }

    bool IMoveSpeedModifiable.ResistsFullStop => monster != null && monster.isBoss;

    [Header("Combat")]
    public MonsterCombat combat;

    protected virtual void Awake()
    {
        startPoint = transform.position.x;
    }

    protected virtual void Start()
    {
        if (transform.localScale.x > 0)
        {
            isFacingRight = true;
            patrolDir = 1f;
        }
        else
        {
            isFacingRight = false;
            patrolDir = -1f;
        }
    }

    public virtual void flip()
    {
        patrolDir *= -1f;
        isFacingRight = !isFacingRight;
        transform.localScale = new Vector3(isFacingRight ? 1 : -1, 1, 1);
    }
}