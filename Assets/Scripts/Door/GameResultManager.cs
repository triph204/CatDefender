using UnityEngine;

public class GameResultManager : MonoBehaviour
{
    [SerializeField] private BaseDoor door;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    void Start()
    {
        door.OnDoorDestroyed += ShowLosePanel;
        waveManager.OnAllWavesCompleted += ShowWinPanel;

        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }

    void ShowWinPanel()
    {
        winPanel.SetActive(true);
        Time.timeScale = 0f; // dừng game lại (tùy chọn)
    }

    void ShowLosePanel()
    {
        losePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    void OnDestroy()
    {
        door.OnDoorDestroyed -= ShowLosePanel;
        waveManager.OnAllWavesCompleted -= ShowWinPanel;
    }
   
}