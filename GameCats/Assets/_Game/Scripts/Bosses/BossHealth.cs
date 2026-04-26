// BossHealth.cs
using UnityEngine;

public class BossHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth;
    private float currentHealth;

    public bool IsDead => currentHealth <= 0;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount, GameObject source)
    {
        if (IsDead) return;

        currentHealth -= amount;
        if (IsDead)
        {
            Die();
        }
    }

    private void Die()
    {
        // Handle boss death (e.g., play death animation, notify LevelManager)
        Destroy(gameObject); // Example action on death
    }
}