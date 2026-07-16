using UnityEngine;

public interface ITargetFinder
{
    Transform FindTarget(Vector3 origin, float range);
}