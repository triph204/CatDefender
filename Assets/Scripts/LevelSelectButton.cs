using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelSelectButton : MonoBehaviour
{
    [SerializeField] private int levelIndex = 1;
    [SerializeField] private string sceneName = "Level1";
    [SerializeField] private Button button;
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private TextMeshProUGUI levelNumberText;
    [SerializeField] private SceneLoad sceneLoad; // dùng lại SceneLoad đã có sẵn

    void Start()
    {
        RefreshUI();
        button.onClick.AddListener(OnClicked);
    }

    void RefreshUI()
    {
        bool unlocked = LevelProgress.IsLevelUnlocked(levelIndex);

        if (lockIcon != null)
            lockIcon.SetActive(!unlocked);

        button.interactable = unlocked;

        if (levelNumberText != null)
            levelNumberText.text = levelIndex.ToString();
    }

    void OnClicked()
    {
        if (!LevelProgress.IsLevelUnlocked(levelIndex))
        {
            Debug.Log($"Level {levelIndex} đang bị khóa!");
            GameToast.Show($"Level {levelIndex} đang bị khóa!");
            return;
        }

        if (sceneLoad != null)
            sceneLoad.LoadScene(sceneName);
    }
}