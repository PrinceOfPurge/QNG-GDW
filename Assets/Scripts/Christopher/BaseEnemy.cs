using UnityEngine;
using System.Collections;

public abstract class BaseEnemy : MonoBehaviour
{

    public abstract void attack();
    [SerializeField] protected float health = 25f;

    [SerializeField]
    private float maxHealth = 100.0f;

    void Start()
    {
        health = maxHealth;
    }
    void OnEnable()
    {
        attack();

    }
    private void OnDisable()
    {
        ResetEnemy();
    }

    // return an available instance in the pool
    private void ReturnToPool()
    {
        EnemyWaveManager.Instance.ReturnEnemy(this.gameObject);
    }
    private void ResetEnemy()
    {
        health = maxHealth;
    }
    public void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0.0f)
            ReturnToPool();
    }

    public void setActivate()
    {
        gameObject.SetActive(true);

    }

    public void setDeactivate()
    {
        gameObject.SetActive(false);
    }

}
