using UnityEngine;
using System.Collections.Generic;

public class CatSelectionManager : MonoBehaviour
{
    [SerializeField] private List<CatSelectPanel> allPanels; // kéo cả 12 panel vào đây
    private CatSelectPanel currentSelected;

    void Awake()
    {
        foreach (var panel in allPanels)
        {
            if (panel == null) continue;
            panel.OnPanelClicked += HandlePanelClicked;
        }
    }

    void HandlePanelClicked(CatSelectPanel clickedPanel)
    {
        // Tắt highlight tất cả trước
        foreach (var panel in allPanels)
        {
            if (panel == null) continue;
            panel.SetHighlight(panel == clickedPanel);
        }
        currentSelected = clickedPanel;
        // TODO: xử lý thêm logic khi chọn mèo (ví dụ hiện thông tin mèo đó)
    }

    void OnDestroy()
    {
        foreach (var panel in allPanels)
        {
            if (panel == null) continue;
            panel.OnPanelClicked -= HandlePanelClicked;
        }
    }
}