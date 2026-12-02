// using UnityEngine;

// public class SkillCastState : State
// {
//     private AnimationClip clip;

//     public void SetClip(AnimationClip newClip) => clip = newClip;

//     public override bool CanEnter() => playerControl.instance.isCasting;

//     public override void Enter()
//     {
//         if (clip == null) return;
//         animator.Play(clip.name);
//     }

//     public override void Do()
//     {
//         if (clip == null) { IsComplete = true; return; }
//         if (time >= clip.length) IsComplete = true;
//     }

//     public override void Exit() { }
// }
