using UnityEngine;

[CreateAssetMenu(fileName = "Wave Data", menuName = "Wave Data")]
public class WaveData : SpawnData
{
    [Header("Wave Data")]

    [Tooltip("Keep spawning until the number of enemies reach this number.")]
    [Min(0)] public int StartingSpawnCount = 0;

    [Tooltip("The maximum number of enemies can be spawned.")]
    [Min(1)] public uint totalSpawns = uint.MaxValue;

    public bool isBoss = false;

    [System.Flags] public enum WaveExitCondition
    {
        ExitWhenTimesUp = 1,
        ExitWhenAllHasSpawned = 2,
        ManualExit = 3,
    }
    [Tooltip("Set the condition to trigger the exit of the wave.")]
    public WaveExitCondition exitConditions = (WaveExitCondition)1;

    [Tooltip("The wave only advances when all the enemies are killed.")]
    public bool mustKillAllEnemies = false;

    [HideInInspector] public uint currentSpawnCount;

    public override GameObject[] GetSpawns(int totalSpawns = 0)
    {
        if (isBoss) {
            GameObject[] boss = new GameObject[1];
            boss[0] = spawnedEnemyPrefab[Random.Range(0, spawnedEnemyPrefab.Length)];
            return boss;
        }

        int enemiesToSpawn = Random.Range(spawnPerIntervals.x, spawnPerIntervals.y);

        if (totalSpawns + enemiesToSpawn < StartingSpawnCount) enemiesToSpawn = StartingSpawnCount - totalSpawns;

        GameObject[] result = new GameObject[enemiesToSpawn];
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            // Pick one randomly and put it into the array
            result[i] = spawnedEnemyPrefab[Random.Range(0, spawnedEnemyPrefab.Length)];
        }

        return result;
    }
}
