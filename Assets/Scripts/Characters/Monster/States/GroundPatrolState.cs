using UnityEngine;

public class GroundPatrolState : patrolState
{

    [Header("Checker")]
    public GameObject wallCheck;
    public GameObject groundCheck;
    public LayerMask groundLayer;
    public LayerMask wallLayer;

    // แยก Radius ออกจากกัน
    public float groundCheckRadius = 0.2f;
    public float wallCheckRadius = 0.2f;

    public bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.transform.position, groundCheckRadius, groundLayer);
    }

    public bool IsWall()
    {
        return Physics2D.OverlapCircle(wallCheck.transform.position, wallCheckRadius, wallLayer);
    }
    private void Update()
    {
        if (IsGrounded())
        {
            
        }
    }

    public override void Do()
    {
        if (IsWall() || (!IsGrounded()))
        {
            monsterCore.flip();
            return;
        }

        rb.linearVelocity = new Vector2(monsterCore.monster.basespeed * monsterCore.patrolDir * monsterCore.moveSpeedMultiplier, rb.linearVelocity.y);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        if (wallCheck != null)
            Gizmos.DrawWireSphere(wallCheck.transform.position, wallCheckRadius);
        if (groundCheck != null)
            Gizmos.DrawWireSphere(groundCheck.transform.position, groundCheckRadius);
    }
}
