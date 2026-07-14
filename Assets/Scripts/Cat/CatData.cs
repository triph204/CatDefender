using UnityEngine;

[CreateAssetMenu(fileName = "CatData", menuName = "Game/Cat Data")]
public class CatData : ScriptableObject
{
    public string catId;
    public string catName;
    public GameObject catPrefab; // đổi từ Sprite sang GameObject prefab
    public int maxLevel = 10;
    public int segmentsPerLevel = 4;

    [Header("Damage")]
    public int baseDamage = 10;
    public int damagePerLevel = 5;

    [Header("Fire Rate")]
    public float baseFireRate = 1f;
    public float fireRatePerLevel = 0.1f;

    [Header("Detection Range")]
    public float baseDetectionRange = 5f;
    public float detectionRangePerLevel = 0.3f;

    [Header("Bullet Speed")]
    public float baseBulletSpeed = 8f;
    public float bulletSpeedPerLevel = 0.5f;

    public int GetDamageForLevel(int level) => baseDamage + (level - 1) * damagePerLevel;
    public float GetFireRateForLevel(int level) => baseFireRate + (level - 1) * fireRatePerLevel;
    public float GetDetectionRangeForLevel(int level) => baseDetectionRange + (level - 1) * detectionRangePerLevel;
    public float GetBulletSpeedForLevel(int level) => baseBulletSpeed + (level - 1) * bulletSpeedPerLevel;
}