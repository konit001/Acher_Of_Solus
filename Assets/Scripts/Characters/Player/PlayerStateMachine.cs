using UnityEngine.UI;
using UnityEngine;

public class PlayerStateMachine : Core
{
    public static PlayerStateMachine instance;
    [Header(" Sprite Charecter (For Edite Mode Only)")]
    public SpriteRenderer charecter;

    [Header("State Machine")]
    public State IdleState;
    public State MoveState;
    public State DashState;
    public State SpearAttackState;
    public State GunAttackState;
    public State SkillCastState;

    void Awake()
    {
        instance = this;
        charecter.enabled = false;
    }
    void Start()
    {
        setupInstances();
        stateMacines.set(IdleState);
    }

    void Update()
    {
        selectState();
        stateMacines.state.Do();
    }
}
