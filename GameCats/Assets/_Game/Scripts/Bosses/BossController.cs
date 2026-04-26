// BossController.cs
using UnityEngine;

public class BossController : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;
    public float moveSpeed;
    public float contactDamage;
    public float phaseTwoHealthPercent;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void ActivateBoss()
    {
        // Logic to activate the boss when the player enters the arena
    }

    public void Attack()
    {
        // Logic for the boss to attack the player
    }

    public void ChangePhase()
    {
        // Logic to change the boss's phase when health is below a certain threshold
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Logic for boss death
    }
}