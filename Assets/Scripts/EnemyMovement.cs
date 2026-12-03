using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Mode")]
    [SerializeField] private bool useDirtyFlag = true;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float stoppingDistance = 1.5f;

    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Dirty Flag Settings")]
    [SerializeField] private float targetMoveThreshold = 0.5f;

    private Transform target;
    private Collider targetCollider;
    private GameObject player;
    private IDamageable _playerDamageable;

    // attack timing
    private float nextAttackTime;

    // dirty flag
    private bool _isDirty = true;
    private Vector3 _lastTargetPosition;
    private Vector3 _movedDirection;
    private Quaternion _lookRotation;

    // distance threshold
    private float _threshold;
    private float _attackRanges;
    private float _stoppingDistances;

    private void Awake()
    {
        // calculate distances to avoid recalculating every update
        _threshold = targetMoveThreshold * targetMoveThreshold;
        _attackRanges = attackRange * attackRange;
        _stoppingDistances = stoppingDistance * stoppingDistance;
    }

    private void Start()
    {
        GameObject truckObj = GameObject.FindGameObjectWithTag("Truck");
        player = GameObject.FindGameObjectWithTag("Player");

        if (truckObj != null)
        {
            target = truckObj.transform;
            targetCollider = truckObj.GetComponentInChildren<Collider>();
            _lastTargetPosition = target.position;
            SetDirty();
        }
        else
        {
            Debug.LogError("Truck tag not found");
        }

        if (player != null)
        {
            // get component once instead of calling it every attack
            _playerDamageable = player.GetComponent<IDamageable>();
        }
        else
        {
            Debug.Log("Player not found");
        }
    }

    private void Update()
    {
        if (target == null)
        {
            return;
        }

        // Measure to the exterior surface of the truck's collider so enemies don't walk inside
        Vector3 targetPoint = targetCollider != null
            ? targetCollider.ClosestPoint(transform.position)
            : target.position;

        if (useDirtyFlag)
        {
            // shows optimization
            if ((target.position - _lastTargetPosition).sqrMagnitude > _threshold)
            {
                _lastTargetPosition = target.position;
                SetDirty();
            }

            float sqrDistance = (targetPoint - transform.position).sqrMagnitude;
            if (sqrDistance <= _attackRanges)
            {
                Attack();
            }
            else
            {
                MoveTowardsTarget(sqrDistance, targetPoint);
            }
        }
        else
        {
            // shows unoptimization
            float distance = Vector3.Distance(transform.position, targetPoint);
            if (distance <= attackRange)
            {
                AttackNoOptimize();
            }
            else
            {
                MoveTowardsTargetNoOptimize(distance, targetPoint);
            }
        }
    }

    private void MoveTowardsTarget(float sqrDistance, Vector3 targetPoint)
    {
        if (sqrDistance <= _stoppingDistances)
            return;

        if (_isDirty)
        {
            Vector3 direction = (targetPoint - transform.position).normalized;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f)
            {
                _movedDirection = direction;
                _lookRotation = Quaternion.LookRotation(_movedDirection);
            }
            _isDirty = false;
        }

        transform.position += _movedDirection * (moveSpeed * Time.deltaTime);
        transform.rotation = _lookRotation;
    }

    private void Attack()
    {
        if (_isDirty)
        {
            Vector3 lookpos = new Vector3(target.position.x, transform.position.y, target.position.z);
            transform.LookAt(lookpos);
            _isDirty = false;
        }

        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        if (_playerDamageable != null)
        {
            _playerDamageable.TakeDamage(attackDamage);
        }
    }

    private void MoveTowardsTargetNoOptimize(float distance, Vector3 targetPoint)
    {
        if (distance <= stoppingDistance)
        {
            return;
        }

        Vector3 direction = (targetPoint - transform.position).normalized;
        direction.y = 0f;
        transform.position += direction * (moveSpeed * Time.deltaTime);
        FaceTarget();
    }

    private void AttackNoOptimize()
    {
        FaceTarget();
        if (Time.time < nextAttackTime)
        {
            return;
        }

        nextAttackTime = Time.time + attackCooldown;
        player.GetComponent<IDamageable>()?.TakeDamage(attackDamage);
    }

    private void FaceTarget()
    {
        transform.LookAt(new Vector3(target.position.x, transform.position.y, target.position.z));
    }

    private void OnEnable()
    {
        SetDirty();
    }

    private void SetDirty()
    {
        _isDirty = true;
    }
}