using UnityEngine;

public class TabManager : MonoBehaviour
{
    public GameObject homePanel, upgradePanel, shopPanel, moneyPanel;
    public ToggleButtonEffect homeButton, catButton, shopButton;

    private ToggleButtonEffect currentButton;

    private void Start()
    {
        ShowHome(playSound: false);
    }

    public void ShowHome() => ShowHome(true);
    public void ShowUpgrade() => ShowUpgrade(true);
    public void ShowShop() => ShowShop(true);

    private void ShowHome(bool playSound)
    {
        if (currentButton == homeButton) return;
        HideAllPanels();
        homePanel.SetActive(true);
        SetSelectedButton(homeButton, playSound);
    }

    private void ShowUpgrade(bool playSound)
    {
        if (currentButton == catButton) return;
        HideAllPanels();
        moneyPanel.SetActive(true);
        upgradePanel.SetActive(true);
        SetSelectedButton(catButton, playSound);
    }

    private void ShowShop(bool playSound)
    {
        if (currentButton == shopButton) return;
        HideAllPanels();
        moneyPanel.SetActive(true);
        shopPanel.SetActive(true);
        SetSelectedButton(shopButton, playSound);
    }

    void SetSelectedButton(ToggleButtonEffect selected, bool playSound)
    {
        homeButton.SetSelected(selected == homeButton);
        catButton.SetSelected(selected == catButton);
        shopButton.SetSelected(selected == shopButton);

        currentButton = selected;

        if (playSound && Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.SWAP);
    }

    void HideAllPanels()
    {
        if (homePanel != null) homePanel.SetActive(false);
        if (upgradePanel != null) upgradePanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (moneyPanel != null) moneyPanel.SetActive(false);
    }
}