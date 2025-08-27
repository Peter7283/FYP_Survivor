using UnityEngine;

// Abstract, cannot use directly
public abstract class SpawnData : ScriptableObject
{
    [Tooltip("A list of possible GameObject that can be spawned.")]
    public GameObject[] spawnedEnemyPrefab = new GameObject[1];

    [Tooltip("Time between each object spawns in seconds.")]
    public Vector2 spawnIntervals = new Vector2(2, 3);

    [Tooltip("How many objects should spawn each time.")]
    public Vector2Int spawnPerIntervals = new Vector2Int(1, 1);

    [Tooltip("How long should this wave lasts in seconds.")]
    [Min(0.1f)] public float spawnDuration = 60;

    public virtual GameObject[] GetSpawns(int totalEnemies = 0)
    {
        // How many enemies should spawn
        int enemiesToSpawn = Random.Range(spawnPerIntervals.x, spawnPerIntervals.y);

        GameObject[] result = new GameObject[enemiesToSpawn];
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            // Pick one randomly and put it into the array
            result[i] = spawnedEnemyPrefab[Random.Range(0, spawnedEnemyPrefab.Length)];
        }

        return result;
    }

    public virtual float GetSpawnInterval()
    {
        return Random.Range(spawnIntervals.x, spawnIntervals.y);
    }    
}
