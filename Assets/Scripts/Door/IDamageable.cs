public interface IDamageable
{
    void TakeDamage(int amount);
    bool IsDestroyed { get; }
}