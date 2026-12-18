using UnityEngine;

public class MonsterStateMachine : Core
{
    void Start()
    {
        setupInstances();
        selectState();
    }

    void Update()
    {
        selectState();
        stateMacines.state.Do();
    }
}
