using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using TMPro;

[System.Serializable]
public class WaveData
{
    [Header("Normal Enemy")]
    public GameObject[] enemyPrefabs;
    public int enemyCount;

    [Header("Boss")]
    public GameObject bossPrefab;

    public enum SpawnType
    {
        NormalOnly,
        BossEveryXEnemy,
        BossOnly
    }

    public SpawnType spawnType = SpawnType.NormalOnly;

    [Tooltip("Chỉ dùng cho BossEveryXEnemy")]
    public int bossEvery = 10;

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
    private bool canStart = false;

    public event Action OnAllWavesCompleted;

    private void Start()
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
        yield return new WaitUntil(() => canStart);

        while (currentWaveIndex < waves.Count)
        {
            UpdateWaveText();

            yield return SpawnWave(waves[currentWaveIndex]);

            yield return new WaitUntil(() => aliveEnemyCount <= 0);

            currentWaveIndex++;

            if (currentWaveIndex < waves.Count)
                yield return new WaitForSeconds(delayBetweenWaves);
        }

        OnAllWavesCompleted?.Invoke();
    }

    IEnumerator SpawnWave(WaveData wave)
    {
        switch (wave.spawnType)
        {
            case WaveData.SpawnType.NormalOnly:

                for (int i = 0; i < wave.enemyCount; i++)
                {
                    SpawnEnemy(wave);
                    yield return new WaitForSeconds(wave.spawnInterval);
                }

                break;

            case WaveData.SpawnType.BossEveryXEnemy:

                for (int i = 1; i <= wave.enemyCount; i++)
                {
                    SpawnEnemy(wave);
                    yield return new WaitForSeconds(wave.spawnInterval);

                    if (wave.bossPrefab != null &&
                        wave.bossEvery > 0 &&
                        i % wave.bossEvery == 0)
                    {
                        SpawnBoss(wave);
                        yield return new WaitForSeconds(wave.spawnInterval);
                    }
                }

                break;

            case WaveData.SpawnType.BossOnly:

                for (int i = 0; i < wave.enemyCount; i++)
                {
                    SpawnBoss(wave);
                    yield return new WaitForSeconds(wave.spawnInterval);
                }

                break;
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

        GameObject prefab =
            wave.enemyPrefabs[UnityEngine.Random.Range(0, wave.enemyPrefabs.Length)];

        Transform spawn =
            spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];

        // ===== DÙNG POOL =====
        GameObject enemy = EnemyPoolManager.Instance.Spawn(
            prefab,
            spawn.position,
            Quaternion.identity);

        EnemyAI ai = enemy.GetComponent<EnemyAI>();
        if (ai != null)
            ai.SetTarget(targetDoor);

        EnemyHealth health = enemy.GetComponent<EnemyHealth>();

        if (health != null)
        {
            aliveEnemyCount++;

            // tránh đăng ký nhiều lần khi object được tái sử dụng
            health.OnDeath -= OnEnemyDeath;
            health.OnDeath += OnEnemyDeath;
        }
    }

    void SpawnBoss(WaveData wave)
    {
        if (wave.bossPrefab == null)
        {
            Debug.LogWarning("Wave chưa gán Boss Prefab!", this);
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("WaveManager chưa gán Spawn Points!", this);
            return;
        }

        Transform spawn =
            spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];

        // ===== DÙNG POOL =====
        GameObject boss = EnemyPoolManager.Instance.Spawn(
            wave.bossPrefab,
            spawn.position,
            Quaternion.identity);

        EnemyAI ai = boss.GetComponent<EnemyAI>();
        if (ai != null)
            ai.SetTarget(targetDoor);

        EnemyHealth health = boss.GetComponent<EnemyHealth>();

        if (health != null)
        {
            aliveEnemyCount++;

            health.OnDeath -= OnEnemyDeath;
            health.OnDeath += OnEnemyDeath;
        }
    }

    void OnEnemyDeath()
    {
        aliveEnemyCount--;
    }

    void UpdateWaveText()
    {
        if (waveText != null)
            waveText.text = $"{currentWaveIndex + 1}/{waves.Count}";
    }

    void HandleGameOver()
    {
        StopAllCoroutines();
    }
}