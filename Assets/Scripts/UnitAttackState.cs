using UnityEngine;

public class UnitAttackState : IUnitState
{
    private readonly UnitController _unit;
    private float _timer;

    public UnitAttackState(UnitController unit) => _unit = unit;

    public void Enter()
    {
        _unit.Agent.isStopped = true;
        _timer = _unit.attackInterval * 0.5f;
    }

    public void Exit() { }

    public void Tick()
    {
        if (ShouldExitState())
        {
            _unit.StateMachine.Change(_unit.MoveState);
            return;
        }

        RotateTowardsTarget();

        _timer += Time.deltaTime;
        if (_timer >= _unit.attackInterval)
        {
            _unit.PerformAttack();
            _timer = 0;
        }
    }

    private bool ShouldExitState()
    {
        if (_unit.Target == null || _unit.Target.IsDead) return true;
        return Vector3.Distance(_unit.transform.position, _unit.Target.transform.position) > _unit.attackRange;
    }

    private void RotateTowardsTarget()
    {
        Vector3 dir = (_unit.Target.transform.position - _unit.transform.position).normalized;
        dir.y = 0; // Keep level
        if (dir != Vector3.zero)
        {
            Quaternion lookRot = Quaternion.LookRotation(dir);
            _unit.transform.rotation = Quaternion.Slerp(_unit.transform.rotation, lookRot, Time.deltaTime * 10f);
        }
    }
}