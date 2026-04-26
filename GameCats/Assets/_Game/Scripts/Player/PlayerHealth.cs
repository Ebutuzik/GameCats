// PlayerHealth.cs
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            // Handle player death
            Die();
        }
    }

    public bool IsDead => currentHealth <= 0;

    public void ResetHealth()
    {
        currentHealth = maxHealth;
    }

    private void Die()
    {
        // Implement death logic (e.g., trigger death animation, notify game manager)
    }
}