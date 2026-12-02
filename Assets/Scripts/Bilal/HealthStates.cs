using UnityEngine;

//main state interface
public interface IHealthState
{
    void Handle(HealthStateContext context);
}
public class HealthStateContext
{
    public IHealthState CurrentState { get; private set; }
    public float CurrentHealth { get; private set; }
    public float MaxHealth { get; private set; }

    public string Summary
    {
        get { return CurrentHealth.ToString("0") + "/" + MaxHealth.ToString("0"); }
    }
    public HealthStateContext(IHealthState initialState)
    {
        CurrentState = initialState;
    }
    // when the starting state is set it does it quietly because nothing is looged when the game started
    public void UpdateHealth(float current, float max)
    {
        CurrentHealth = current;
        MaxHealth = max;
    }

    public void Transition(IHealthState newState)
    {
        CurrentState = newState;
        CurrentState.Handle(this);
    }
}
// various states
public class HealthyState : IHealthState
{
    public void Handle(HealthStateContext context)
    {
        Debug.Log("<color=green>Health is stable again (" + context.Summary + ").</color>");
    }
}
public class LowHealthState : IHealthState
{
    public void Handle(HealthStateContext context)
    {
        Debug.Log("<color=orange>WARNING: Low health! (" + context.Summary + ")</color>");
    }
}
public class CriticalHealthState : IHealthState
{
    public void Handle(HealthStateContext context)
    {
        Debug.Log("<color=red>CRITICAL HEALTH! You are about to die! (" + context.Summary + ")</color>");
    }
}
public class DeadHealthState : IHealthState
{
    public void Handle(HealthStateContext context)
    {
        Debug.Log("Health monitor stopped: the player is dead.");
    }
}