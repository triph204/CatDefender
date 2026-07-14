using UnityEngine;

public class CatShooter : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private CatData catData;

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;

    private float fireCooldown;
    private Transform currentTarget;

    private int currentDamage;
    private float currentFireRate;
    private float currentDetectionRange;
    private float currentBulletSpeed;

    public string GetCatId() => catData.catId;
    void HandleUpgrade(string catId)
    {
        if (catId == catData.catId)
            RefreshStatsFromLevel();
    }

    void Start()
    {
        RefreshStatsFromLevel();
    }

    public void RefreshStatsFromLevel()
    {
        int level = CatProgressReader.GetCurrentLevel(catData.catId);
        currentDamage = catData.GetDamageForLevel(level);
        currentFireRate = catData.GetFireRateForLevel(level);
        currentDetectionRange = catData.GetDetectionRangeForLevel(level);
        currentBulletSpeed = catData.GetBulletSpeedForLevel(level);
    }

    void Update()
    {
        fireCooldown -= Time.deltaTime;
        currentTarget = FindNearestEnemy();

        Debug.Log($"[SHOOT DEBUG] {gameObject.name}: target={(currentTarget == null ? "NULL" : currentTarget.name)}, cooldown={fireCooldown:F2}");

        if (currentTarget != null && fireCooldown <= 0f)
        {
            TriggerShoot();
            fireCooldown = 1f / currentFireRate;
        }
    }

    void TriggerShoot()
    {
        animator.SetTrigger("Shoot");
    }

    public void SpawnBullet()
    {
        if (currentTarget == null) return;

        GameObject bulletObj = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Vector2 direction = (currentTarget.position - firePoint.position).normalized;

        Bullet bullet = bulletObj.GetComponent<Bullet>();
        bullet.Initialize(direction, currentBulletSpeed, currentDamage);
    }

    Transform FindNearestEnemy()
    {
        int enemyLayer = LayerMask.GetMask("Enemy");
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, currentDetectionRange, enemyLayer);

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
}