// DamageHitbox.cs
using UnityEngine;

public class DamageHitbox : MonoBehaviour
{
    [SerializeField] private float damageAmount;
    [SerializeField] private float lifetime;

    private void OnEnable()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(damageAmount, gameObject);
        }
    }
}