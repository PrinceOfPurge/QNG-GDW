using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : Subject, IDamageable
{

    [SerializeField] 
    private float MaxHealth = 100;
    private float health;


    private void Start()
    {
        health = MaxHealth;
    }

    public event System.Action<float, float> OnHealthChanged;

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0f)
        {
            Die();
        }


        NotifyObserver(PlayerEvents.tookDamage, health, MaxHealth);
        OnHealthChanged?.Invoke(health, MaxHealth);
    }

    private void Die()
    {
        //Debug.Log("Player Dead!");
    }

}
