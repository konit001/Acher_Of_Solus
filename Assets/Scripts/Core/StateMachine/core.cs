using UnityEngine;
using System.Linq;

public abstract class Core : MonoBehaviour
{
    public Animator animator;
    public Rigidbody2D rb;
    public stateMacines stateMacines;
    public stateMacines AdditiveMachine;

    [SerializeField] protected State[] childStates;

    public void setupInstances()
    {
        stateMacines = new stateMacines();
        AdditiveMachine = new stateMacines();

        stateMacines.layer = StateLayer.Base;
        AdditiveMachine.layer = StateLayer.Additive;

        childStates = GetSortedChildStates();

        foreach (State state in childStates)
        {
            state.SetCore(this);
            state.macine = (state.layer == StateLayer.Base) ? stateMacines : AdditiveMachine;
        }
    }
    
    protected virtual void selectState()
    {
        foreach (State s in childStates)
        {
            if (s.CanEnter())
            {
                stateMacines.set(s);
                return;
            }
        }
    }
    
    protected virtual void OnValidate()
    {
        childStates = GetSortedChildStates();
    }

        private State[] GetSortedChildStates()
    {
        return GetComponentsInChildren<State>().OrderByDescending(s => s.priority).ToArray();
    }
}
