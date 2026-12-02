using UnityEngine;

public abstract class Enemy : Core, IMoveSpeedModifiable
{
    public enemyStatus enemy;

    [Header("Enemy Type")]
    public EntityType enemyType;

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

    bool IMoveSpeedModifiable.ResistsFullStop => enemy != null && enemy.isBoss;

    [Header("State Machine & Combat")]
    public enemyCombat combat;

    protected virtual void Awake()
    {
        startPoint = transform.position.x;
    }

    protected virtual void Start()
    {
        setupInstances();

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

        selectState();
    }

    protected virtual void Update()
    {
        selectState();
        stateMacines.state.Do();
    }

    public virtual void flip()
    {
        patrolDir *= -1f;
        isFacingRight = !isFacingRight;
        transform.localScale = new Vector3(isFacingRight ? 1 : -1, 1, 1);
    }

    protected abstract void OnDrawGizmosSelected();
}