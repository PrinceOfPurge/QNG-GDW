using UnityEngine;

public class LowHealthObserver : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    //thresholds for the fractions of max health

    [SerializeField, Range(0f, 1f)] private float lowThreshold = 0.5f;
    [SerializeField, Range(0f, 1f)] private float criticalThreshold = 0.25f;
    private HealthStateContext _context;
    private IHealthState _healthy;
    private IHealthState _low;
    private IHealthState _critical;
    private IHealthState _dead;

    private void Awake()
    {
        if (playerHealth == null)
        {
            playerHealth = FindObjectOfType<PlayerHealth>();
        }
        // states
        _healthy = new HealthyState();
        _low = new LowHealthState();
        _critical = new CriticalHealthState();
        _dead = new DeadHealthState();
        // initialized
        _context = new HealthStateContext(_healthy);
    }
    private void OnEnable()
    {
        // subscribed
       if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += HandleHealthChanged;
        }
    }
    private void OnDisable()
    {
        // unsubscribed
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= HandleHealthChanged;
        }
    }
    private void HandleHealthChanged(float current, float max)
    {
        _context.UpdateHealth(current, max);
        IHealthState next = ChooseState(current, max);
        if (next != _context.CurrentState)
        {
            _context.Transition(next);
        }
    }
    private IHealthState ChooseState(float current, float max)
    {
        if (current <= 0f)
        {
            return _dead;
        }
        if (max <= 0f)
        {
            return _healthy;
        }
        float fraction = current / max;
        if(fraction <= criticalThreshold)
        {
            return _critical;
        }
        if(fraction <= lowThreshold)
        {
            return _low;
        }
        return _healthy;
    }

}
// 