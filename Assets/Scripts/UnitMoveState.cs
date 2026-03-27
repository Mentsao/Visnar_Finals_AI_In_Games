using UnityEngine;

public class UnitMoveState : IUnitState
{
    private readonly UnitController _unit;
    public UnitMoveState(UnitController unit) => _unit = unit;

    public void Enter() => _unit.Agent.isStopped = false;
    public void Exit() { }

    public void Tick()
    {
        if (_unit.Target == null)
        {
            _unit.Agent.isStopped = true;
            return;
        }

        _unit.Agent.SetDestination(_unit.Target.transform.position);

        float dist = Vector3.Distance(_unit.transform.position, _unit.Target.transform.position);
        if (dist <= _unit.attackRange)
        {
            _unit.StateMachine.Change(_unit.AttackState);
        }
    }
}