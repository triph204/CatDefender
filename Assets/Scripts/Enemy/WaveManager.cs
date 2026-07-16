using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using TMPro; // nếu dùng TextMeshPro

[System.Serializable]
public class WaveData
{
    public GameObject[] enemyPrefabs;
    public int enemyCount;
    public float spawnInterval = 0.5f;
}

public class WaveManager : MonoBehaviour
{
    [SerializeField] private List<WaveData> waves;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private BaseDoor targetDoor;
    [SerializeField] private float delayBetweenWaves = 3f;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI waveText;

    private int currentWaveIndex = 0;
    private int aliveEnemyCount = 0;
    private bool canStart = false; // cờ chờ tín hiệu bắt đầu

    public event Action OnAllWavesCompleted;

    void Start()
    {
        targetDoor.OnDoorDestroyed += HandleGameOver;
        StartCoroutine(RunWaves());
    }

    public void BeginSpawning()
    {
        canStart = true;
    }

    IEnumerator RunWaves()
    {
        yield return new WaitUntil(() => canStart); // đứng chờ ở đây cho tới khi được phép chạy

        while (currentWaveIndex < waves.Count)
        {
            UpdateWaveText();

            yield return StartCoroutine(SpawnWave(waves[currentWaveIndex]));

            yield return new WaitUntil(() => aliveEnemyCount <= 0);

            currentWaveIndex++;

            if (currentWaveIndex < waves.Count)
                yield return new WaitForSeconds(delayBetweenWaves);
        }

        OnAllWavesCompleted?.Invoke();
    }

    IEnumerator SpawnWave(WaveData wave)
    {
        for (int i = 0; i < wave.enemyCount; i++)
        {
            SpawnEnemy(wave);
            yield return new WaitForSeconds(wave.spawnInterval);
        }
    }

    void SpawnEnemy(WaveData wave)
    {
        if (wave.enemyPrefabs == null || wave.enemyPrefabs.Length == 0)
        {
            Debug.LogError("Wave chưa gán Enemy Prefabs!", this);
            return;
        }
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("WaveManager chưa gán Spawn Points!", this);
            return;
        }

        GameObject prefab = wave.enemyPrefabs[UnityEngine.Random.Range(0, wave.enemyPrefabs.Length)];
        Transform spawnPoint = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];

        GameObject enemy = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        EnemyAI ai = enemy.GetComponent<EnemyAI>();
        ai.SetTarget(targetDoor);

        aliveEnemyCount++;

        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        if (health != null)
            health.OnDeath += () => aliveEnemyCount--;
    }

    void UpdateWaveText()
    {
        if (waveText != null)
            waveText.text = $" {currentWaveIndex + 1}/{waves.Count}";
    }

    void HandleGameOver()
    {
        StopAllCoroutines();
    }
}