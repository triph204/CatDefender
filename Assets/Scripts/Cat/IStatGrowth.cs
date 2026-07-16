using UnityEngine;

public interface IStatGrowth
{
    float GetValue(float baseValue, float perLevel, int level);
}

public class LinearGrowth : IStatGrowth
{
    public float GetValue(float baseValue, float perLevel, int level)
        => baseValue + (level - 1) * perLevel;
}

public class ExponentialGrowth : IStatGrowth
{
    [UnityEngine.Range(1f, 1.5f)] public float multiplier = 1.1f;

    public float GetValue(float baseValue, float perLevel, int level)
        => baseValue * Mathf.Pow(multiplier, level - 1);
}