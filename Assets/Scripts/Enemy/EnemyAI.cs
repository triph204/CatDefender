using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private Animator animator;

    [Header("Walk Sound")]
    [SerializeField] private AudioSource walkAudioSource;
    [SerializeField] private AudioClip walkClip;

    [Header("Blocker Detection")]
    [SerializeField] private LayerMask blockerLayer;
    [SerializeField] private float blockerDetectionRange = 1.5f;

    private Vector2 targetPoint;
    private IDamageable targetDamageable;

    private IDamageable currentBlocker;
    private Transform currentBlockerTransform;

    private bool isAttacking = false;

    private void OnEnable()
    {
        currentBlocker = null;
        currentBlockerTransform = null;

        targetDamageable = null;

        isAttacking = false;

        animator.SetBool("IsAttacking", false);
        Audio.instance.PlaySound(Audio.instance.zomattack);
        if (walkAudioSource != null)
        {
            walkAudioSource.clip = walkClip;
            walkAudioSource.loop = true;
            walkAudioSource.Play();
        }
    }

    private void OnDisable()
    {
        if (walkAudioSource != null)
            walkAudioSource.Stop();
    }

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
            // Không tự tính damage ở đây nữa -> chờ Animation Event gọi DealDamage()
        }
    }

    void CheckForBlocker()
    {
        if (currentBlocker != null && !currentBlocker.IsDestroyed) return;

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

    public void DealDamage()
    {
        bool hasActiveBlocker = currentBlocker != null && !currentBlocker.IsDestroyed;
        IDamageable activeTarget = hasActiveBlocker ? currentBlocker : targetDamageable;

        if (activeTarget != null)
            activeTarget.TakeDamage(damage);
    }

    void SetAttackingState(bool attacking)
    {
        if (isAttacking == attacking) return;
        isAttacking = attacking;
        animator.SetBool("IsAttacking", attacking);

        if (walkAudioSource != null)
        {
            if (attacking)
                walkAudioSource.Stop();
            else
                walkAudioSource.Play();
        }
    }
}