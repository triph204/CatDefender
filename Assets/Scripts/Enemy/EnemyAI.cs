using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackInterval = 1f;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private Animator animator;

    private Vector2 targetPoint; // ĐIỂM CỐ ĐỊNH riêng cho từng con quái
    private IDamageable targetDamageable;
    private float attackTimer;
    private bool isAttacking = false;

    public void SetTarget(BaseDoor door)
    {
        targetPoint = door.GetRandomPointOnWall(); // mỗi quái tự chọn 1 điểm khác nhau ngay khi spawn
        targetDamageable = door;
    }

    void Update()
    {
        if (targetDamageable == null || targetDamageable.IsDestroyed) return;

        float distance = Vector2.Distance(transform.position, targetPoint);

        if (distance > attackRange)
        {
            SetAttackingState(false);
            MoveTowardTarget();
        }
        else
        {
            SetAttackingState(true);
            AttackTarget();
        }
    }

    void MoveTowardTarget()
    {
        Vector2 direction = (targetPoint - (Vector2)transform.position).normalized;
        transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);

       
    }

    void AttackTarget()
    {
        attackTimer += Time.deltaTime;
        if (attackTimer >= attackInterval)
        {
            targetDamageable.TakeDamage(damage);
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