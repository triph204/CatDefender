using UnityEngine;
using System;
using System.Collections;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 30;
    [SerializeField] private Animator animator;
    [SerializeField] private float destroyDelay = 1f; // thời gian chờ animation Die chạy xong

    private int currentHealth;

    public bool IsDestroyed { get; private set; }
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    public event Action OnDeath;
    public event Action<int, int> OnHealthChanged;

    void Awake() => currentHealth = maxHealth;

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
        OnDeath?.Invoke(); // báo cho WaveManager biết ngay (trừ aliveEnemyCount ngay, không cần đợi animation)
        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.enemyDeath);
        // Tắt các component gây cản trở animation chết (AI, Collider...)
        var enemyAI = GetComponent<EnemyAI>();
        if (enemyAI != null) enemyAI.enabled = false;

        var collider = GetComponent<Collider2D>();
        if (collider != null) collider.enabled = false;

        if (animator != null)
        {
            animator.SetTrigger("Die");
            StartCoroutine(DestroyAfterAnimation());
        }
        else
        {
            Destroy(gameObject); // fallback nếu không có animator
        }
    }

    IEnumerator DestroyAfterAnimation()
    {
        yield return new WaitForSeconds(destroyDelay);
        Destroy(gameObject);
    }
}