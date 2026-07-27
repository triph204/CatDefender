using UnityEngine;

public class CatIconClick : MonoBehaviour
{
    [SerializeField] private UpgradeSlot upgradeSlot;

    void OnMouseDown()
    {
        upgradeSlot.ShowStatsPanel();
    }
}