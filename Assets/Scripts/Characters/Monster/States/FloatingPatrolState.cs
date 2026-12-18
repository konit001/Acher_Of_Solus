using UnityEngine;

public class FloatingPatrolState : patrolState
{
    [Header("Patrol Distance")]
    public float patrolDistanceLeft;
    public float patrolDistanceRight;

    public override void Do()
    {
        float leftPos = monsterCore.startPoint - patrolDistanceLeft;
        float rightPos = monsterCore.startPoint + patrolDistanceRight;

        bool hitLeft = monsterCore.transform.position.x <= leftPos && monsterCore.patrolDir < 0f;
        bool hitRight = monsterCore.transform.position.x >= rightPos && monsterCore.patrolDir > 0f;

        if (hitLeft || hitRight)
        {
            monsterCore.flip();
            return;
        }

        rb.linearVelocity = new Vector2(monsterCore.monster.basespeed * monsterCore.patrolDir * monsterCore.moveSpeedMultiplier, 0f);
    }

    void OnDrawGizmosSelected()
    {
        if (monsterCore == null) return;

        // patrol length
        Gizmos.color = Color.cyan;
        Vector3 position = monsterCore.transform.position;
        float originPoint = Application.isPlaying ? monsterCore.startPoint : position.x;
        Vector3 leftPos = new Vector3(originPoint - patrolDistanceLeft, position.y + 1, position.z);
        Vector3 rightPos = new Vector3(originPoint + patrolDistanceRight, position.y + 1, position.z);
        Gizmos.DrawLine(leftPos, rightPos);
        Gizmos.DrawLine(leftPos + Vector3.up * 0.5f, leftPos + Vector3.down * 0.5f);
        Gizmos.DrawLine(rightPos + Vector3.up * 0.5f, rightPos + Vector3.down * 0.5f);
    }
}
