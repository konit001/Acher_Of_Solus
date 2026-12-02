using UnityEngine;
using Player.Input;

public class PlayerMoveState : State
{
    public AnimationClip anim;
    public playerControl input;

    public override bool CanEnter()
    {
        bool hasVelocity = rb.linearVelocity.sqrMagnitude > 0.1f;
        bool hasMoveInput = userInput.instance.moveInput.sqrMagnitude > 0.01f;
        bool isMoving = hasVelocity || hasMoveInput;

        return isMoving && !input.isDashing;
    }

    public override void Enter()
    {
        animator.Play(anim.name);
    }
    public override void Do()
    {
        if (rb.linearVelocity.x != 0 && !input.isDashing)
        {
            IsComplete = true;
        }
    }
    public override void Exit() { }
}
