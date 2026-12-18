using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Phase
{
    [Range(0f, 100f)] public float startHpPercent = 100f;
    public State[] attacks;
}

public class BossStateMachine : MonsterStateMachine
{
    public MonsterHealth Health;
    public MonsterCombat combat;
    public State Cooldown;
    public State stunState;

    public Phase[] phases;

    public bool forceStun;

    protected override void selectState()
    {
        State current = stateMacines.state;

        if (forceStun)
        {
            forceStun = false;
            stateMacines.set(stunState, true);
            return;
        }

        if (current != null && current != Cooldown && !current.IsComplete) return;

        float hpPercent = Health.CurrentHp / Health.MaxHealth * 100f;
        State[] attacks = phases[0].attacks;

        foreach (Phase phase in phases)
        {
            if (hpPercent <= phase.startHpPercent) attacks = phase.attacks;
        }

        List<State> usable = new List<State>();
        foreach (State attack in attacks)
        {
            if (attack.CanEnter()) usable.Add(attack);
        }

        if (usable.Count == 0)
        {
            stateMacines.set(Cooldown);
            return;
        }

        stateMacines.set(usable[Random.Range(0, usable.Count)], true);
    }
}