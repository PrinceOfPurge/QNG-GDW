using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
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
    private GameObject player;
    private IDamageable _playerDamageable;
    private float nextAttackTime;
    private bool _isDirty = true;
    private Vector3 _lastTargetPosition;
    private Vector3 _movedDirection;
    private Quaternion _lookRotation;
    private float _threshold;
    private float _attackRanges;
    private float _stoppingDistances;

    private void Start()
    {
        target = GameObject.FindGameObjectWithTag("Truck").transform;
        player = GameObject.FindGameObjectWithTag("Player");

        if (target != null)
        {
            _lastTargetPosition = target.position;
            SetDirty();
        }
        if (player != null)
        {
            // get component once instead of calling it every attack
            _playerDamageable = player.GetComponent<IDamageable>();

        }
        if (target == null)
        {
            Debug.LogError("Truck tag not found");
        }
        if (player == null)
        {
            Debug.Log("Player not found");
        }
    }

    private void Update()
    {
        if (target == null)
            return;
        if((target.position - _lastTargetPosition).sqrMagnitude > _threshold)
        {
            _lastTargetPosition = target.position;
            SetDirty();
        }

        float distance = (target.position - transform.position).sqrMagnitude;

        if (distance <= attackRange)
        {
            Attack();
        }
        else
        {
            MoveTowardsTarget(distance);
        }
    }
    

    private void MoveTowardsTarget(float distance)
    {
        if (distance <= stoppingDistance)
            return;
        if (_isDirty)
        {
            Vector3 direction = (_lastTargetPosition - transform.position).normalized;
            direction.y = 0f;
            _movedDirection = direction;
            _lookRotation = Quaternion.LookRotation(_movedDirection);
        }
        _isDirty = false;
        //FaceTarget();
        transform.position += _movedDirection * (moveSpeed * Time.deltaTime);
        transform.rotation = _lookRotation;
    }

    private void Attack()
    {
        if (_isDirty)
        {
            Vector3 lookpos = new Vector3(target.position.x, transform.position.y, transform.position.z);
            transform.LookAt(lookpos);
            _isDirty = false;
        }
        //FaceTarget();

        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        //Debug.Log(gameObject.name + ". Damage delt: " + attackDamage);
        player.GetComponent<IDamageable>().TakeDamage(attackDamage);
    }

    private void FaceTarget()
    {
        transform.LookAt(new Vector3(target.position.x, transform.position.y, target.position.z));
    }
    // dirty flag 
    private void Awake()
    {
        // calculate distances to avoid recalculating every update
        _threshold = targetMoveThreshold * targetMoveThreshold;
        _attackRanges = attackRange * attackRange;
        _stoppingDistances = stoppingDistance * stoppingDistance;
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
