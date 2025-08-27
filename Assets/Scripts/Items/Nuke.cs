using UnityEngine;

public class Nuke : CollectibleItems
{
    protected override void CollectEffect()
    {
        base.CollectEffect();
        base.PlaySFX();

        EnemyStats[] allEnemies = FindObjectsByType<EnemyStats>(FindObjectsSortMode.None);
        foreach (EnemyStats enemy in allEnemies)
        {
            enemy.TakeDamage(50, transform.position, false, 0, 0);
        }
    }
}
