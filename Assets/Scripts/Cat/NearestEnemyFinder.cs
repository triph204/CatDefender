using UnityEngine;

public class NearestEnemyFinder : ITargetFinder
{
    private readonly LayerMask enemyLayer;

    public NearestEnemyFinder(LayerMask enemyLayer)
    {
        this.enemyLayer = enemyLayer;
    }

    public Transform FindTarget(Vector3 origin, float range)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin, range, enemyLayer);

        Transform nearest = null;
        float minDist = Mathf.Infinity;

        foreach (var hit in hits)
        {
            float dist = Vector2.Distance(origin, hit.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = hit.transform;
            }
        }
        return nearest;
    }
}