public interface IUnitState
{
    void Enter();
    void Tick();
    void Exit();
}

public class UnitStateMachine
{
    public IUnitState CurrentState { get; private set; }

    public void Change(IUnitState next)
    {
        if (next == null || next == CurrentState) return;

        CurrentState?.Exit();
        CurrentState = next;
        CurrentState.Enter();
    }

    public void Tick() => CurrentState?.Tick();
}