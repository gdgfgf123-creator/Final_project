using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public Enemy[] enemyPrefabs;

        [Min(1)] public int enemyCount = 5;
        [Min(0.01f)] public float spawnInterval = 0.5f;
    }

    [Header("Opening Dialogue")]
    [SerializeField] private OpeningDialogue openingDialogue;

    [Header("Enemy Waves")]
    [SerializeField] private Wave[] waves;
    [SerializeField] private Transform[] spawnPoints;

    [SerializeField, Min(0f)]
    private float timeBetweenWaves = 3f;

    [Header("Stage 1")]
    [SerializeField] private Boss bossPrefab;
    [SerializeField] private Transform bossSpawnPoint;

    [Header("Stage 2")]
    [SerializeField] private Wave[] stageTwoWaves;
    [SerializeField] private Boss stageTwoBossPrefab;

    [Header("Stage 3")]
    [SerializeField] private Boss stageThreeBossPrefab;

    [SerializeField, Min(1)]
    private int stageThreeWaveCount = 5;

    [SerializeField, Min(1)]
    private int stageThreeEnemyCount = 15;

    [SerializeField]
    private float stageThreeSpawnInterval = 0.3f;

    [Header("Stage 4 - Boss Rush")]
    [SerializeField] private Boss[] bossRushPrefabs;

    [SerializeField]
    private float timeBetweenBosses = 3f;

    [SerializeField]
    private bool spawnNormalEnemiesInBossRush = true;

    [SerializeField]
    private float rushEnemyInterval = 5f;

    [SerializeField, Min(0)]
    private int maxRushEnemies = 3;

    private readonly List<Enemy> aliveEnemies =
        new List<Enemy>();

    private readonly List<Enemy> reusedEnemyPrefabs =
        new List<Enemy>();

    public int CurrentStage { get; private set; } = 1;

    private IEnumerator Start()
    {
        if (openingDialogue != null)
        {
            openingDialogue.PlayStory();

            while (openingDialogue.IsPlaying)
                yield return null;

            openingDialogue.gameObject.SetActive(false);
        }

        if (bossPrefab == null || bossSpawnPoint == null)
        {
            Debug.LogError("Boss Prefab or Spawn Point missing.");
            yield break;
        }

        if (!ValidateWaves(waves) ||
            !ValidateWaves(stageTwoWaves))
            yield break;

        CollectEnemyPrefabs(waves);
        CollectEnemyPrefabs(stageTwoWaves);

        // Stage 1: Victoria

        CurrentStage = 1;

        yield return RunWaves(waves);

        Boss stageOneBoss = SpawnBoss(bossPrefab);

        // Stage 2: Datura

        if (TryGetComponent(out LevelManager levelManager))
        {
            yield return levelManager.WaitForStageOneClear(
                stageOneBoss
            );
        }
        else
        {
            yield return WaitForBossClear(stageOneBoss);
        }

        CurrentStage = 2;

        Debug.Log("Stage 2 Started!");

        yield return RunWaves(stageTwoWaves);

        if (stageTwoBossPrefab != null)
        {
            Boss stageTwoBoss =
                SpawnBoss(stageTwoBossPrefab);

            yield return WaitForBossClear(stageTwoBoss);
        }

        // Stage 3: Belle

        CurrentStage = 3;

        Debug.Log("Stage 3 Started!");

        yield return RunStageThree();

        if (stageThreeBossPrefab != null)
        {
            Boss stageThreeBoss =
                SpawnBoss(stageThreeBossPrefab);

            yield return WaitForBossClear(stageThreeBoss);
        }

        // Stage 4: Boss Rush

        CurrentStage = 4;

        Debug.Log("Boss Rush Started!");

        yield return RunBossRush();

        Debug.Log("All Stages Cleared!");
    }

    private void CollectEnemyPrefabs(Wave[] stageWaves)
    {
        if (stageWaves == null)
            return;

        foreach (Wave wave in stageWaves)
        {
            if (wave == null || wave.enemyPrefabs == null)
                continue;

            foreach (Enemy prefab in wave.enemyPrefabs)
            {
                if (prefab == null || prefab is Boss)
                    continue;

                if (!reusedEnemyPrefabs.Contains(prefab))
                    reusedEnemyPrefabs.Add(prefab);
            }
        }
    }

    private IEnumerator RunStageThree()
    {
        if (reusedEnemyPrefabs.Count == 0)
            yield break;

        Wave[] generatedWaves =
            new Wave[stageThreeWaveCount];

        for (int i = 0; i < generatedWaves.Length; i++)
        {
            generatedWaves[i] = new Wave
            {
                enemyPrefabs = reusedEnemyPrefabs.ToArray(),
                enemyCount = stageThreeEnemyCount,
                spawnInterval = stageThreeSpawnInterval
            };
        }

        yield return RunWaves(generatedWaves);
    }

    private IEnumerator RunBossRush()
    {
        if (bossRushPrefabs == null ||
            bossRushPrefabs.Length == 0)
            yield break;

        foreach (Boss prefab in bossRushPrefabs)
        {
            if (prefab == null)
                continue;

            yield return new WaitForSeconds(
                timeBetweenBosses
            );

            Boss boss = SpawnBoss(prefab);

            boss.SetPhaseTwoEnabled(false);

            float nextEnemySpawn =
                Time.time + rushEnemyInterval;

            while (boss != null)
            {
                RemoveDeadEnemies();

                if (boss.CurrentHP > 0 &&
                    spawnNormalEnemiesInBossRush &&
                    Time.time >= nextEnemySpawn &&
                    aliveEnemies.Count < maxRushEnemies)
                {
                    SpawnRandomEnemy();

                    nextEnemySpawn =
                        Time.time + rushEnemyInterval;
                }

                yield return null;
            }

            yield return WaitForEnemiesClear();
        }
    }

    private void SpawnRandomEnemy()
    {
        if (reusedEnemyPrefabs.Count == 0 ||
            spawnPoints == null ||
            spawnPoints.Length == 0)
            return;

        Enemy prefab = reusedEnemyPrefabs[
            Random.Range(0, reusedEnemyPrefabs.Count)
        ];

        Transform point = spawnPoints[
            Random.Range(0, spawnPoints.Length)
        ];

        if (point == null)
            return;

        Enemy enemy = Instantiate(
            prefab,
            point.position,
            point.rotation
        );

        aliveEnemies.Add(enemy);
    }

    private IEnumerator RunWaves(Wave[] stageWaves)
    {
        if (stageWaves == null)
            yield break;

        for (int waveIndex = 0;
             waveIndex < stageWaves.Length;
             waveIndex++)
        {
            Wave wave = stageWaves[waveIndex];

            yield return new WaitForSeconds(
                timeBetweenWaves
            );

            Debug.Log(
                $"Stage {CurrentStage} - Wave {waveIndex + 1}"
            );

            for (int i = 0; i < wave.enemyCount; i++)
            {
                Enemy prefab = wave.enemyPrefabs[
                    Random.Range(0, wave.enemyPrefabs.Length)
                ];

                Transform point = spawnPoints[
                    Random.Range(0, spawnPoints.Length)
                ];

                Enemy enemy = Instantiate(
                    prefab,
                    point.position,
                    point.rotation
                );

                aliveEnemies.Add(enemy);

                yield return new WaitForSeconds(
                    wave.spawnInterval
                );
            }

            yield return WaitForEnemiesClear();
        }
    }

    private void RemoveDeadEnemies()
    {
        aliveEnemies.RemoveAll(
            enemy => enemy == null ||
                     enemy.CurrentHP <= 0
        );
    }

    private IEnumerator WaitForEnemiesClear()
    {
        RemoveDeadEnemies();

        while (aliveEnemies.Count > 0)
        {
            RemoveDeadEnemies();

            yield return null;
        }
    }

    private IEnumerator WaitForBossClear(Boss boss)
    {
        while (boss != null)
            yield return null;
    }

    private Boss SpawnBoss(Boss prefab)
    {
        Boss boss = Instantiate(
            prefab,
            bossSpawnPoint.position,
            bossSpawnPoint.rotation
        );

        BossHealthUI healthUI =
            boss.GetComponentInChildren<BossHealthUI>(true);

        if (healthUI != null)
            healthUI.Show(boss);

        return boss;
    }

    private bool ValidateWaves(Wave[] stageWaves)
    {
        if (stageWaves == null || stageWaves.Length == 0)
            return true;

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("Spawn Points missing.");
            return false;
        }

        foreach (Transform point in spawnPoints)
        {
            if (point == null)
            {
                Debug.LogError("Empty Spawn Point.");
                return false;
            }
        }

        foreach (Wave wave in stageWaves)
        {
            if (wave == null ||
                wave.enemyPrefabs == null ||
                wave.enemyPrefabs.Length == 0)
            {
                Debug.LogError("Enemy Prefabs missing.");
                return false;
            }

            foreach (Enemy prefab in wave.enemyPrefabs)
            {
                if (prefab == null || prefab is Boss)
                {
                    Debug.LogError("Invalid Enemy Prefab.");
                    return false;
                }
            }
        }

        return true;
    }
}