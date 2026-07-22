using UnityEngine;
using TMPro;

public class BattlePrepManager : MonoBehaviour
{
    [Header("Prep Settings")]
    [SerializeField] private float prepTime = 30f;

    [Header("References")]
    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField] private WaveManager wavesManager;

    private float timer;
    private bool battleStarted;

    void Start()
    {
        timer = prepTime;
        battleStarted = false;
        if (Audio.instance != null)
            Audio.instance.PlaySound(Audio.instance.ccountdown);
        UpdateCountdownText();
    }

    void Update()
    {
        if (battleStarted) return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            timer = 0f;
            UpdateCountdownText();
            StartBattle();
            return;
        }

        UpdateCountdownText();
    }

    void UpdateCountdownText()
    {
        if (countdownText != null)
            countdownText.text = Mathf.CeilToInt(timer).ToString();
    }

    void StartBattle()
    {
        battleStarted = true;

        if (countdownText != null)
            countdownText.gameObject.SetActive(false);

        if (wavesManager != null)
            wavesManager.BeginSpawning();
    }
}