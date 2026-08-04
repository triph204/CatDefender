using UnityEngine;
using System;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 30;
    [SerializeField] private Animator animator;

    [Header("Reward")]
    [SerializeField] private int goldReward = 10;

    private int currentHealth;

    public bool IsDestroyed { get; private set; }
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    public event Action OnDeath;
    public event Action<int, int> OnHealthChanged;

    void Awake()
    {
        currentHealth = maxHealth;
    }
    private void OnEnable()
    {
        currentHealth = maxHealth;

        IsDestroyed = false;

        GetComponent<Collider2D>().enabled = true;

        if (animator != null)
        {
            animator.ResetTrigger("Die");
            animator.Play("Idle", 0, 0);
        }
    }
    public void TakeDamage(int amount)
    {
        if (IsDestroyed) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        IsDestroyed = true;
        OnDeath?.Invoke();

        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.zomdie);

        if (CoinFxManager.instance != null)
            CoinFxManager.instance.SpawnCoin(transform.position, goldReward);

        var enemyAI = GetComponent<EnemyAI>();
        if (enemyAI != null)
            enemyAI.enabled = false;

        var collider = GetComponent<Collider2D>();
        if (collider != null)
            collider.enabled = false;

        if (animator != null)
        {
            animator.SetTrigger("Die");
        }
        else
        {
            EnemyPoolManager.Instance.Despawn(gameObject);
        }
    }

    public void DestroyEnemy()
    {
        EnemyPoolManager.Instance.Despawn(gameObject);
    }
}