using UnityEngine;

[CreateAssetMenu(fileName = "CatData", menuName = "Game/Cat Data")]
public class CatData : ScriptableObject
{
    [Header("Unlock")]
    public int unlockCost = 500;
    public bool isDefaultUnlocked = false;

    public string catId;
    public string catName;
    public GameObject catPrefab;
    public int maxLevel = 10;
    public int segmentsPerLevel = 4;

    [Header("Upgrade Cost")]
    public int upgradeBaseCost = 50;
    public int upgradeCostPerLevel = 20;

    [Header("Base Stats")]
    public float baseDamage = 10;
    public float damagePerLevel = 5;
    public float baseFireRate = 1f;
    public float fireRatePerLevel = 0.1f;
    public float baseDetectionRange = 5f;
    public float detectionRangePerLevel = 0.3f;
    public float baseBulletSpeed = 8f;
    public float bulletSpeedPerLevel = 0.5f;

    private readonly IStatGrowth growth = new LinearGrowth();

    public int GetDamageForLevel(int level) => Mathf.RoundToInt(growth.GetValue(baseDamage, damagePerLevel, level));
    public float GetFireRateForLevel(int level) => growth.GetValue(baseFireRate, fireRatePerLevel, level);
    public float GetDetectionRangeForLevel(int level) => growth.GetValue(baseDetectionRange, detectionRangePerLevel, level);
    public int GetUpgradeCost(int currentLevel)
    {
        return upgradeBaseCost + (currentLevel - 1) * upgradeCostPerLevel;
    }
    public float GetBulletSpeedForLevel(int level) => growth.GetValue(baseBulletSpeed, bulletSpeedPerLevel, level);
}