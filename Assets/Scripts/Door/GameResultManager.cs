using UnityEngine;

public class GameResultManager : MonoBehaviour
{
    [SerializeField] private int levelIndex = 1; // gán đúng số level của Scene này (VD Level2 -> điền 2)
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
        Time.timeScale = 0f;

        LevelProgress.MarkLevelCompleted(levelIndex); // đánh dấu level này đã qua
        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.win);
    }

    void ShowLosePanel()
    {
        losePanel.SetActive(true);
        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.lose);
        Time.timeScale = 0f;
    }

    void OnDestroy()
    {
        door.OnDoorDestroyed -= ShowLosePanel;
        waveManager.OnAllWavesCompleted -= ShowWinPanel;
    }
}