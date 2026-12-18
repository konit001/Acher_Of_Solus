using UnityEngine;

public abstract class patrolState : State
{
    public AnimationClip anim;
    public Monster monsterCore;

    public override bool CanEnter() => true;

    public override void Enter()
    {
        if (anim != null)
            animator.Play(anim.name);
    }
    public override void Do()
    {    }
    public override void Exit() { }
}
