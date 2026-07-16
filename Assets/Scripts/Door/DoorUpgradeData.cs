using UnityEngine;

[CreateAssetMenu(fileName = "DoorUpgradeData", menuName = "Game/Door Upgrade Data")]
public class DoorUpgradeData : ScriptableObject
{
    public string doorUpgradeId = "door_wall";
    public int maxLevel = 10;
    public int baseHealth = 500;
    public int healthPerLevel = 200;
    public int baseCost = 100;
    public int costIncreasePerLevel = 50;

    public int GetHealthForLevel(int level)
    {
        return baseHealth + (level - 1) * healthPerLevel;
    }

    public int GetCostForLevel(int currentLevel)
    {
        return baseCost + currentLevel * costIncreasePerLevel;
    }
}