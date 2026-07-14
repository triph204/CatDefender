using UnityEngine;

public class LobbyCat : MonoBehaviour, ISelectable
{
    private Vector3 lobbyOriginalPosition;
    private Transform lobbyOriginalParent;
    private PlacementSlot currentSlot;

    void Start()
    {
        lobbyOriginalPosition = transform.position;
        lobbyOriginalParent = transform.parent;

        CatShooter shooter = GetComponent<CatShooter>();
        if (shooter != null)
            shooter.enabled = false;
    }

    void OnMouseDown()
    {
        if (currentSlot != null) return;
        PlacedCatSelectionManager.Select(this);
    }

    public void SetHighlight(bool on)
    {
        // không cần hiệu ứng viền cho mèo ở lobby
    }

    public void MoveToSlot(PlacementSlot slot)
    {
        currentSlot = slot;
        transform.SetParent(slot.transform);
        transform.localPosition = Vector3.zero;

        CatShooter shooter = GetComponent<CatShooter>();
        if (shooter != null)
        {
            shooter.enabled = true;
            shooter.RefreshStatsFromLevel();
        }
    }

    public void ReturnToLobby()
    {
        currentSlot = null;
        transform.SetParent(lobbyOriginalParent);
        transform.position = lobbyOriginalPosition;

        CatShooter shooter = GetComponent<CatShooter>();
        if (shooter != null)
            shooter.enabled = false;
    }

    public bool IsPlaced => currentSlot != null;
}