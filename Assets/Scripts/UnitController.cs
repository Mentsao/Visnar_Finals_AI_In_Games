using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(Animator))]
public class UnitController : MonoBehaviour
{
    public enum UnitType { Thrower1, Thrower2, Puncher, Kicker }

    [Header("Team Configuration")]
    public int teamID;

    [Header("Unit Profile")]
    public UnitType type;
    public float health = 100f;
    public float moveSpeed = 3.5f;
    public float attackRange = 2f;
    public float attackInterval = 1.5f;
    public float damage = 10f;

    [Header("Projectiles")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    public NavMeshAgent Agent { get; private set; }
    public Animator Anim { get; private set; }
    public UnitController Target { get; private set; }
    public UnitStateMachine StateMachine { get; private set; }

    public UnitMoveState MoveState { get; private set; }
    public UnitAttackState AttackState { get; private set; }

    public bool IsDead { get; private set; }

    private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");
    private static readonly int HitHash = Animator.StringToHash("Hit");
    private static readonly int DeathHash = Animator.StringToHash("Death");
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
        Anim = GetComponent<Animator>();
        Agent.speed = moveSpeed;

        StateMachine = new UnitStateMachine();
        MoveState = new UnitMoveState(this);
        AttackState = new UnitAttackState(this);
    }

    void Start() => StateMachine.Change(MoveState);

    void Update()
    {
        if (IsDead) return;

        FindNearestEnemy();
        StateMachine.Tick();
        UpdateAnimations();
    }

    private void UpdateAnimations()
    {
        Anim.SetBool(IsRunningHash, Agent.velocity.sqrMagnitude > 0.01f);
    }

    private void FindNearestEnemy()
    {
        var allUnits = FindObjectsByType<UnitController>(FindObjectsSortMode.None);
        float closestDist = Mathf.Infinity;
        UnitController closestEnemy = null;

        foreach (var unit in allUnits)
        {
            if (unit.teamID == teamID || unit.IsDead) continue;

            float dist = Vector3.Distance(transform.position, unit.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closestEnemy = unit;
            }
        }
        Target = closestEnemy;
    }

    public void PerformAttack()
    {
        if (Target == null) return;
        Anim.SetTrigger(AttackHash);
    }

    // --- ANIMATION EVENT RECEIVERS ---

    public void AnimationEvent_FireProjectile()
    {
        if (Target == null || IsDead) return;

        if (type == UnitType.Thrower1 || type == UnitType.Thrower2)
        {
            if (projectilePrefab && firePoint)
            {
                var proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
                proj.GetComponent<Projectile>().Setup(Target.transform, damage);
            }
        }
    }

    public void AnimationEvent_ApplyMeleeDamage()
    {
        if (Target == null || IsDead) return;

        if (type == UnitType.Puncher || type == UnitType.Kicker)
        {
            float finalDamage = (type == UnitType.Kicker && Random.value <= 0.40f)
                ? damage * 3
                : damage;

            Target.TakeDamage(finalDamage);
        }
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;
        health -= amount;
        Anim.SetTrigger(HitHash);
        if (health <= 0) Die();
    }

    private void Die()
    {
        IsDead = true;
        Agent.isStopped = true;
        Anim.SetTrigger(DeathHash);
        GetComponent<Collider>().enabled = false;
        Destroy(gameObject, 4f);
    }
}