using UnityEngine;
using System.Collections.Generic;

public class CatSelectionManager : MonoBehaviour
{
    [SerializeField] private List<CatSelectPanel> allPanels; 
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
      
        foreach (var panel in allPanels)
        {
            if (panel == null) continue;
            panel.SetHighlight(panel == clickedPanel);
        }
        currentSelected = clickedPanel;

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