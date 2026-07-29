using UnityEngine;
using System;

public class BlockerCat : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;

    [Header("Attack")]
    [SerializeField] private int attackDamage = 15;
    [SerializeField] private float attackInterval = 1f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private Animator animator;
    [Header("Attack Audio")]
[SerializeField] private AudioSource attackAudio;
    private float attackTimer;
    private Transform currentTarget;

    public bool IsDestroyed { get; private set; }
    public event Action OnDeath;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void SetMaxHealth(int hp)
    {
        maxHealth = hp;
        currentHealth = hp;
    }

    public void SetAttackStats(int damage, float interval, float range)
    {
        attackDamage = damage;
        attackInterval = interval;
        attackRange = range;
    }

    public void SetEnemyLayer(LayerMask layer)
    {
        enemyLayer = layer;
    }

    public void SetAnimator(Animator anim)
    {
        animator = anim;
    }

    void Update()
    {
        if (IsDestroyed) return;

        currentTarget = FindNearestEnemy();

        if (currentTarget != null)
        {
            attackTimer += Time.deltaTime;
            if (attackTimer >= attackInterval)
            {
                AttackTarget(currentTarget);
                attackTimer = 0;
            }
        }
    }

    Transform FindNearestEnemy()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);

        Transform nearest = null;
        float minDist = Mathf.Infinity;

        foreach (var hit in hits)
        {
            float dist = Vector2.Distance(transform.position, hit.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = hit.transform;
            }
        }
        return nearest;
    }

    void AttackTarget(Transform target)
    {
        if (animator != null)
            animator.SetTrigger("Attack");

        IDamageable damageable = target.GetComponent<IDamageable>();
        if (damageable != null)
            damageable.TakeDamage(attackDamage);
    }

    public void TakeDamage(int amount)
    {
        if (IsDestroyed) return;

        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            IsDestroyed = true;
            OnDeath?.Invoke();
            Destroy(gameObject);
        }
    }
}