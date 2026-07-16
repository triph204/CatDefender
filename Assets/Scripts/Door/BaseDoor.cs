using UnityEngine;
using System;

public class BaseDoor : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 500;
    [SerializeField] private Collider2D wallCollider; // kéo Collider2D của tường vào đây

    private int currentHealth;

    public bool IsDestroyed { get; private set; }
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    public event Action OnDoorDestroyed;
    public event Action<int, int> OnHealthChanged;
    public event Action<int> OnMaxHealthUpgraded;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public Vector2 GetRandomPointOnWall()
    {
        if (wallCollider == null) return transform.position;

        Bounds bounds = wallCollider.bounds;
        float randomX = UnityEngine.Random.Range(bounds.min.x, bounds.max.x);
        float randomY = UnityEngine.Random.Range(bounds.min.y, bounds.max.y);

        return new Vector2(randomX, randomY);
    }

    public void TakeDamage(int amount)
    {
        if (IsDestroyed) return;
        currentHealth = Mathf.Max(0, currentHealth - amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            IsDestroyed = true;
            OnDoorDestroyed?.Invoke();
        }
    }
    public void UpgradeMaxHealth(int additionalHealth)
    {
        maxHealth += additionalHealth;
        currentHealth = maxHealth; // hồi đầy máu luôn khi nâng cấp (tùy chọn thiết kế)

        OnMaxHealthUpgraded?.Invoke(maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    // Dùng khi muốn set thẳng level-based data thay vì cộng dồn
    public void SetMaxHealth(int newMaxHealth, bool healToFull = true)
    {
        maxHealth = newMaxHealth;
        if (healToFull) currentHealth = maxHealth;

        OnMaxHealthUpgraded?.Invoke(maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    public void Heal(int amount)
    {
        if (IsDestroyed) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
}