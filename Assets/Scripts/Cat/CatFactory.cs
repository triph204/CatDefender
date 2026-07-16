using UnityEngine;

public static class CatFactory
{
    public static GameObject SpawnCat(CatData data, Transform parent, Vector3 localPosition, float scale)
    {
        if (data.catPrefab == null) return null;

        GameObject instance = Object.Instantiate(data.catPrefab, parent);
        instance.transform.localPosition = localPosition;
        instance.transform.localRotation = Quaternion.identity;
        instance.transform.localScale = Vector3.one * scale;

        return instance;
    }
}