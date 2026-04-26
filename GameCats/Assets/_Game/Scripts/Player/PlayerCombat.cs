// PlayerCombat.cs
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private float attackDamage;
    [SerializeField] private float attackCooldown;
    private float lastAttackTime;

    public void Attack(IDamageable target)
    {
        if (CheckCooldown())
        {
            target.TakeDamage(attackDamage, gameObject);
            lastAttackTime = Time.time;
        }
    }

    private bool CheckCooldown()
    {
        return Time.time >= lastAttackTime + attackCooldown;
    }

    public void ApplyDamage(IDamageable target)
    {
        target.TakeDamage(attackDamage, gameObject);
    }
}