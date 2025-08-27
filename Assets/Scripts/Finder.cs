using System.Collections.Generic;
using UnityEngine;

public class Finder : MonoBehaviour
{
    public static Finder instance;
    public float maxValue;

    void Awake()
    {
        if (instance == null) {instance = this;}
        else
        {
            Debug.LogWarning("Only one needed. Delete" + this + "Extra");
        }
    }

    public void AddValue(float value)
    {
        maxValue += value;
    }

    bool ShouldBeTargeted(EnemyStats selectedEnemy)
    {
        // Check if enemy is dead
        if (!selectedEnemy || selectedEnemy.CurrentEnemyState == EnemyStats.EnemyState.IsDead) return false;

        Renderer r = selectedEnemy.GetComponent<Renderer>();

        // Check if enemy is on screen
        if (!r || !r.isVisible)
        {
            return false;
        }

        return true;
    }

    private List<EnemyStats> allEnemies = new();
    public EnemyStats GetNearestEnemy(Vector3 currentPos)
    {
        // Refresh list
        allEnemies = new List<EnemyStats>(FindObjectsByType<EnemyStats>(FindObjectsSortMode.None));

        // No enemies
        if (allEnemies.Count == 0) return null;

        EnemyStats nearestEnemy = allEnemies[0];

        // Has exactly one enemy
        if (allEnemies.Count == 1 && ShouldBeTargeted(allEnemies[0]))
        {
            return nearestEnemy;
        }

        var nearestDistance = Mathf.Infinity;
        for (int i = 0; i < allEnemies.Count; i++)
        {
            // Ignore if the enemy is already dead or not invisible on screen
            if (!ShouldBeTargeted(allEnemies[i])) continue;

            var distance = (currentPos - allEnemies[i].transform.position).sqrMagnitude;
            if (distance < nearestDistance)
            {
                nearestEnemy = allEnemies[i];
                nearestDistance = distance;
            }
        }

        return nearestEnemy;
    }

    public EnemyStats GetRandomEnemy()
    {
        // Refresh list
        allEnemies = new List<EnemyStats>(FindObjectsByType<EnemyStats>(FindObjectsSortMode.None));
        EnemyStats target = null;

        while (!target && allEnemies.Count > 0)
        {
            int index = Random.Range(0, allEnemies.Count);
            target = allEnemies[index];

            if (!ShouldBeTargeted(target))
            {
                allEnemies.RemoveAt(index);
                target = null;
                continue;
            }
        }
        
        allEnemies.Remove(target);
        return target;
    }

    private CollectibleItems[] allItems;
    public CollectibleItems GetNearestItems(Vector3 currentPos)
    {
        allItems = FindObjectsByType<CollectibleItems>(FindObjectsSortMode.None);

        if (allItems.Length == 0) return null;

        CollectibleItems nearestItem = allItems[0];
        if (allItems.Length == 1) return nearestItem;

        var nearestDistance = Mathf.Infinity;
        for (int i = 0; i < allItems.Length; i++)
        {
            var distance = (currentPos - allItems[i].transform.position).sqrMagnitude;
            if (distance < nearestDistance)
            {
                nearestItem = allItems[i];
                nearestDistance = distance;
            }
        }

        return nearestItem;
    }
}