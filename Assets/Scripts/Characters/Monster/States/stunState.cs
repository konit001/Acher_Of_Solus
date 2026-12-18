using UnityEngine;

public class stunState : State
{
    public AnimationClip anim;
    public float stunDuration = 2f;

    public override void Enter()
    {
        rb.linearVelocity = Vector2.zero;

        if (anim != null) animator.Play(anim.name);
    }

    public override void Do()
    {
        rb.linearVelocity = Vector2.zero;

        if (time > stunDuration) IsComplete = true;
    }
}

