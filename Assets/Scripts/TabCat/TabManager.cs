using UnityEngine;

public class TabManager : MonoBehaviour
{
    public GameObject homePanel, upgradePanel, shopPanel;
    public ToggleButtonEffect homeButton, catButton, shopButton;
    private void Start()
    {
        ShowHome();
    }
    public void ShowHome()
    {
        HideAllPanels();
        homePanel.SetActive(true);
        SetSelectedButton(homeButton);
    }

    public void ShowUpgrade()
    {
        HideAllPanels();
        upgradePanel.SetActive(true);
        SetSelectedButton(catButton);
    }

    public void ShowShop()
    {
        HideAllPanels();
        shopPanel.SetActive(true);
        SetSelectedButton(shopButton);
    }

   

    void SetSelectedButton(ToggleButtonEffect selected)
    {
        homeButton.SetSelected(selected == homeButton);
        catButton.SetSelected(selected == catButton);
        shopButton.SetSelected(selected == shopButton);
    }

    void HideAllPanels()
    {
        if (homePanel != null) homePanel.SetActive(false);
        if (upgradePanel != null) upgradePanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
    }
}