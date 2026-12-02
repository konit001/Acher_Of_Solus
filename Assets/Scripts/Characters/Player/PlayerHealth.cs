using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerHealth : CharacterHealth
{
    public playerStatus playerStats;
    public GameObject playerHealthBar;
    
    protected override void Start()
    {
        maxHealth = playerStats.maxHealth;
        currentHp = maxHealth;
        base.Start();
                 
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
    }

    protected override void Die()
    {
        base.Die();
        
        GameOverController.ShowGameOver();
    }
}