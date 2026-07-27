using UnityEngine;
using UnityEngine.UI;

public class ClickOutsideToClose : MonoBehaviour
{
    [SerializeField] private Button backgroundButton;

    private void Awake()
    {
        backgroundButton.onClick.AddListener(Close);
    }

    private void Close()
    {
        StatsPanelUI.Instance.Hide();
    }
}