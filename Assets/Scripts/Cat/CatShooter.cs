using UnityEngine;

public class CatShooter : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private CatData catData;

    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private LayerMask enemyLayer;

    private ITargetFinder targetFinder;
    private IWeapon weapon;

    private float fireCooldown;
    private Transform currentTarget;

    private int currentDamage;
    private float currentFireRate;
    private float currentDetectionRange;
    private float currentBulletSpeed;

    void Awake()
    {
        // Dependency Injection thủ công — dễ thay bằng finder/weapon khác khi cần
        targetFinder = new NearestEnemyFinder(enemyLayer);
        weapon = new BulletWeapon(bulletPrefab);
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
        currentTarget = targetFinder.FindTarget(transform.position, currentDetectionRange);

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

    // Gọi từ Animation Event, giữ nguyên như cũ
    public void SpawnBullet()
    {
        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.bullet);
        weapon.Fire(firePoint, currentTarget, currentDamage, currentBulletSpeed);
    }

    public string GetCatId() => catData.catId;
}