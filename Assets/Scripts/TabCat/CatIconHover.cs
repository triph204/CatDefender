using UnityEngine;

public class CatIconHover : MonoBehaviour
{
    [SerializeField] private UpgradeSlot upgradeSlot;
    [SerializeField] private float holdThreshold = 0.3f; // giữ bao lâu thì tính là long press

    private bool isPressing;
    private float pressTimer;
    private bool panelShown;

    void OnMouseDown()
    {
        isPressing = true;
        pressTimer = 0f;
        panelShown = false;
    }

    void Update()
    {
        if (isPressing)
        {
            pressTimer += Time.deltaTime;

            if (!panelShown && pressTimer >= holdThreshold)
            {
                panelShown = true;
                upgradeSlot.ShowStatsPanel();
            }
        }
    }

    void OnMouseUp()
    {
        isPressing = false;

        if (panelShown && StatsPanelUI.Instance != null)
            StatsPanelUI.Instance.Hide();

        panelShown = false;
    }

    void OnMouseUpAsButton()
    {
        // đảm bảo ẩn panel nếu thả tay ngoài vùng collider ban đầu vẫn tính là up
    }
}