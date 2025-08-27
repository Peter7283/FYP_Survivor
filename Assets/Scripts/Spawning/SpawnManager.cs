using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    int currentWaveID;
    int currentWaveSpawnCount = 0;

    public WaveData[] waveData;
    public GameObject referencePlayer;
    public Camera referenceCamera;

    [Tooltip("Stop spawning new enemies if the number reaches this number for performance")]
    public int maxEnemyCount = 300;
    float spawnTimer;
    float currentWaveDuration = 0f;

    public static SpawnManager instance;

    private void Start()
    {
        if (instance) Debug.LogWarning("More than one manager is detected. Remove the extras.");
        instance = this;
    }

    private void Update()
    {
        spawnTimer -= Time.deltaTime;
        currentWaveDuration += Time.deltaTime;

        if (spawnTimer <= 0)
        {
            if (HasWaveEnded())
            {
                currentWaveID++;
                currentWaveDuration = currentWaveSpawnCount = 0;

                // All waves finished
                if (currentWaveID >= waveData.Length)
                {
                    Debug.Log("All waves have finished");
                    GameManager.instance.AllWaveCompleted();
                    enabled = false;
                }

                return;
            }

            if (!CanSpawnEnemies()) {
                spawnTimer += waveData[currentWaveID].GetSpawnInterval();
                return;
            }

            // Get the enemies prefab from the wavedata
            GameObject[] spawns = waveData[currentWaveID].GetSpawns(EnemyStats.enemyCount);

            foreach (GameObject prefab in spawns) {
                if (!CanSpawnEnemies()) continue;

                Instantiate(prefab, GenerateSpawnPos(), Quaternion.identity);
                currentWaveSpawnCount++;
            }

            spawnTimer += waveData[currentWaveID].GetSpawnInterval();
        }
    }

    public bool CanSpawnEnemies()
    {
        // Don't spawn if total enemies exceed system limit
        if (HasExceedMaxEnemies()) return false;

        // Don't spawn if total enemies exceed current wave limit
        if (instance.currentWaveSpawnCount > instance.waveData[instance.currentWaveID].totalSpawns) return false;

        // Don't spawn if the timer exceeds the current wave duration
        if (instance.currentWaveDuration > instance.waveData[instance.currentWaveID].spawnDuration) return false;
        return true;
    }

    public bool HasExceedMaxEnemies()
    {
        if (!instance) return false;
        return (EnemyStats.enemyCount > instance.maxEnemyCount);
    }

    public bool HasWaveEnded()
    {
        WaveData currentWave = waveData[currentWaveID];

        // Check if the exit condition is set to the timer and the timer exceeds the duration
        if ((currentWave.exitConditions & WaveData.WaveExitCondition.ExitWhenTimesUp) > 0)
            if (currentWaveDuration < currentWave.spawnDuration) return false;

        // Check if the exit condition is set to the no.of enemies and that has fulfilled the requirement
        if ((currentWave.exitConditions & WaveData.WaveExitCondition.ExitWhenAllHasSpawned) > 0)
            if (currentWaveSpawnCount < currentWave.totalSpawns) return false;

        // Only proceed after all enemies of the wave is killed.
        if (currentWave.mustKillAllEnemies && EnemyStats.enemyCount > 0) return false;

        return true;
    }

    void Reset()
    {
        referenceCamera = Camera.main;
    }

    // Generate a position for the enemy to spawn
    public static Vector3 GenerateSpawnPos(float spawnYOffSet = 0f)
    {
        if (!instance.referenceCamera) instance.referenceCamera = Camera.main;

        Vector3 spawnPosScreen = new();
        int side = Random.Range(0, 4);

        switch (side) {
            // Left
            case 0:
                spawnPosScreen = new(-Random.Range(13, 15), 0, Random.Range(-7, 15));
                break;
            // Right
            case 1:
                spawnPosScreen = new(Random.Range(13, 15), 0, Random.Range(-7, 15));
                break;
            // Top
            case 2:
                spawnPosScreen = new(Random.Range(-11, 12), 0, Random.Range(17, 19));
                break;
            // Bottom
            case 3:
                spawnPosScreen = new(Random.Range(-11, 12), 0, -Random.Range(8, 10));
                break;
        }

        Vector3 spawnPos = instance.referencePlayer.transform.position + spawnPosScreen;
        spawnPos.y = spawnYOffSet;
        return spawnPos;
    }
}
