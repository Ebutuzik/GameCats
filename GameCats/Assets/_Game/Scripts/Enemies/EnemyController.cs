// EnemyController.cs
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float moveSpeed;
    public float detectionRange;
    public float attackRange;
    public float attackCooldown;

    private float lastAttackTime;

    private void Update()
    {
        // Implement enemy behavior logic here
    }

    public void Patrol()
    {
        // Logic for patrolling behavior
    }

    public void Chase(Transform player)
    {
        // Logic for chasing the player
    }

    public void Attack()
    {
        // Logic for attacking the player
    }
}