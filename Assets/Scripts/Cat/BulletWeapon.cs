using UnityEngine;

public interface IWeapon
{
    void Fire(Transform firePoint, Transform target, int damage, float bulletSpeed);
}

public class BulletWeapon : IWeapon
{
    private readonly GameObject bulletPrefab;

    public BulletWeapon(GameObject bulletPrefab)
    {
        this.bulletPrefab = bulletPrefab;
    }

    public void Fire(Transform firePoint, Transform target, int damage, float bulletSpeed)
    {
        if (target == null || bulletPrefab == null) return;

        GameObject bulletObj = Object.Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Vector2 direction = (target.position - firePoint.position).normalized;

        Bullet bullet = bulletObj.GetComponent<Bullet>();
        bullet?.Initialize(direction, bulletSpeed, damage);
    }
}