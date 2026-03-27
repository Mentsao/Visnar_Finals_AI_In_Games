using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Projectile : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float speed = 15f;
    [SerializeField] private float autoDestroyTime = 5f;
    [SerializeField] private float hitThreshold = 0.3f;

    private Transform _target;
    private float _damage;
    private bool _hasHit;

    public void Setup(Transform target, float damage)
    {
        _target = target;
        _damage = damage;

        Destroy(gameObject, autoDestroyTime);
    }

    void Update()
    {
        if (_hasHit) return;

        if (_target == null)
        {
            Destroy(gameObject);
            return;
        }

        MoveTowardsTarget();
        CheckCollision();
    }

    private void MoveTowardsTarget()
    {
        Vector3 targetPoint = _target.position + Vector3.up;

        Vector3 direction = (targetPoint - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            transform.forward = direction;
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPoint, speed * Time.deltaTime);
    }

    private void CheckCollision()
    {
        Vector3 targetPoint = _target.position + Vector3.up;

        if (Vector3.Distance(transform.position, targetPoint) < hitThreshold)
        {
            HitTarget();
        }
    }

    private void HitTarget()
    {
        _hasHit = true;

        if (_target.TryGetComponent<UnitController>(out var unit))
        {
            unit.TakeDamage(_damage);
        }

        Destroy(gameObject);
    }
}