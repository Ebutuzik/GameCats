// IDamageable interface for entities that can take damage
public interface IDamageable
{
    void TakeDamage(float amount, GameObject source);
    bool IsDead { get; }
}