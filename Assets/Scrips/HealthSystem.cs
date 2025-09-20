using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    public event EventHandler OnDamage;
    public event EventHandler OnDead;
    private EnemyWaveManager enemyWaveManager;

    [SerializeField] private int healthAmountMax;
    private int healthAmount;

    private void Awake()
    {
        enemyWaveManager = FindAnyObjectByType<EnemyWaveManager>();
        healthAmount = healthAmountMax;
    }

    // Get Damage 
    public void Damage(int damageAmount) 
    {
        healthAmount -= damageAmount;
        healthAmount = Mathf.Clamp(healthAmount, 0, healthAmountMax);

        OnDamage?.Invoke(this, EventArgs.Empty);
        if (IsDead())
        {
            OnDead?.Invoke(this, EventArgs.Empty);
            enemyWaveManager.enemyAlive--;
        }
    }

    public bool IsDead()
    {
        return healthAmount == 0;
    }

    public int GetHealAmount()
    {
        return healthAmount;
    }

    public float GetHealthAmountNormalize()
    {
        return healthAmount / healthAmountMax;
    }

    public void DamageOverTime(int damage, int repeat, float interval)
    {
        StartCoroutine(BurnCoroutine(damage, repeat, interval));
    }

    private IEnumerator BurnCoroutine(int damage, int repeat, float interval)
    {
        for (int i = 0; i < repeat; i++)
        {
            Damage(damage);
            yield return new WaitForSeconds(interval);
        }
    }
}
