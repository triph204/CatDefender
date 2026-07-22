using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackInterval = 1f;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private Animator animator;

    [Header("Blocker Detection")]
    [SerializeField] private LayerMask blockerLayer;
    [SerializeField] private float blockerDetectionRange = 1.5f;

    private Vector2 targetPoint;
    private IDamageable targetDamageable;

    private IDamageable currentBlocker;
    private Transform currentBlockerTransform;

    private float attackTimer;
    private bool isAttacking = false;

    public void SetTarget(BaseDoor door)
    {
        targetPoint = door.GetRandomPointOnWall();
        targetDamageable = door;
    }

    void Update()
    {
        if (targetDamageable == null || targetDamageable.IsDestroyed) return;

        CheckForBlocker();

        bool hasActiveBlocker = currentBlocker != null && !currentBlocker.IsDestroyed;

        IDamageable activeTarget = hasActiveBlocker ? currentBlocker : targetDamageable;
        Vector2 activePos = hasActiveBlocker ? (Vector2)currentBlockerTransform.position : targetPoint;

        float distance = Vector2.Distance(transform.position, activePos);

        if (distance > attackRange)
        {
            SetAttackingState(false);
            MoveToward(activePos);
        }
        else
        {
            SetAttackingState(true);
            AttackTarget(activeTarget);
        }
    }

    void CheckForBlocker()
    {
        if (currentBlocker != null && !currentBlocker.IsDestroyed) return; // đang đánh 1 blocker rồi, không đổi mục tiêu

        Collider2D hit = Physics2D.OverlapCircle(transform.position, blockerDetectionRange, blockerLayer);

        if (hit != null)
        {
            currentBlocker = hit.GetComponent<IDamageable>();
            currentBlockerTransform = hit.transform;
        }
        else
        {
            currentBlocker = null;
            currentBlockerTransform = null;
        }
    }

    void MoveToward(Vector2 point)
    {
        Vector2 direction = (point - (Vector2)transform.position).normalized;
        transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);
    }

    void AttackTarget(IDamageable target)
    {
        attackTimer += Time.deltaTime;
        if (attackTimer >= attackInterval)
        {
            target.TakeDamage(damage);
            attackTimer = 0;
        }
    }

    void SetAttackingState(bool attacking)
    {
        if (isAttacking == attacking) return;
        isAttacking = attacking;
        animator.SetBool("IsAttacking", attacking);
    }
}