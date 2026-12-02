using UnityEngine;

public class GunAttackState : State
{
    public GunWeaponAttack gun;         // ตัวจัดการโจมตีของปืน — บอกว่ากำลังยิง/คูลดาวน์อยู่ไหม

    [Header("Renderers")]
    public SpriteRenderer fullBody;
    public SpriteRenderer gunLegs;
    public SpriteRenderer gunBody;

    [Header("Clips")]
    public AnimationClip bodyShootAnim;
    public AnimationClip legsIdleAnim;
    public AnimationClip legsMoveAnim;
    public int bodyLayerIndex = 1;
    private int lastShotCount;
    private AnimationClip legsClip;

    private bool legsMoving;
    private float bodyStartTime;
    private bool bodyPlaying;

    public override bool CanEnter() => gun.IsBusy || (state == this && !IsComplete);

    public override void Enter()
    {
        fullBody.enabled = false;
        gunLegs.enabled = true;
        gunBody.enabled = true;

        lastShotCount = gun.ShotCount;
        legsClip = null;
        legsMoving = IsMoving();
        PlayLegs();
        StartBody();
    }

    public override void Do()
    {
        // ขาสลับ idle/move ตามความเร็วตลอด ไม่เกี่ยวกับท่อนบน
        bool moving = IsMoving();
        if (moving != legsMoving)
        {
            legsMoving = moving;
            PlayLegs();
        }

        // กดยิงอีกรอบ: รีสตาร์ทเฉพาะท่อนบน ขาไม่ถูกแตะ
        if (gun.ShotCount != lastShotCount)
        {
            lastShotCount = gun.ShotCount;
            StartBody();
        }

        // รอให้ body จบก่อนออกจาก state โดยยังคงแสดง body/leg ทั้งคู่ไว้
        // Exit() จะสลับกลับไปใช้ full body ในเฟรมถัดไป จึงไม่มีช่วงที่เหลือแต่ขา
        if (bodyPlaying && Time.time - bodyStartTime >= bodyShootAnim.length)
        {
            bodyPlaying = false;
            animator.SetLayerWeight(bodyLayerIndex, 0f);
            IsComplete = true;
        }
    }

    public override void Exit()
    {
        gunLegs.enabled = false;
        gunBody.enabled = false;
        fullBody.enabled = true;
        animator.SetLayerWeight(bodyLayerIndex, 0f);
    }

    private void StartBody()
    {
        IsComplete = false;
        bodyStartTime = Time.time;
        bodyPlaying = true;
        gunBody.enabled = true;
        animator.SetLayerWeight(bodyLayerIndex, 1f);
        animator.Play(bodyShootAnim.name, bodyLayerIndex, 0f);
    }

    // เกณฑ์เดียวกับ PlayerMoveState/PlayerIdleState — นับทั้งแกน X และ Y ไม่ใช่แค่แกน X
    private bool IsMoving() => rb.linearVelocity.sqrMagnitude > 0.1f;

    private void PlayLegs()
    {
        var clip = legsMoving ? legsMoveAnim : legsIdleAnim;
         if (clip == legsClip) return;
        
        legsClip = clip;
        animator.Play(clip.name, 0, 0f);
    }
}
