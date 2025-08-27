using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// An aura damages the targets colliding in its range at timed intervals
/// </summary>
public class Aura : WeaponEffects
{
    Dictionary<EnemyStats, float> affectedTargets = new();
    List<EnemyStats> targetsToUnaffect = new();

    private void Start()
    {
        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y - 0.5f, transform.localPosition.z);
    }

    void Update()
    {
        Dictionary<EnemyStats, float> affectedTargsCopy = new(affectedTargets);

        foreach (KeyValuePair<EnemyStats, float> pair in affectedTargsCopy)
        {
            affectedTargets[pair.Key] -= Time.deltaTime;
            if (pair.Value <= 0) 
            {
                if (targetsToUnaffect.Contains(pair.Key))
                {
                    affectedTargets.Remove(pair.Key);
                    targetsToUnaffect.Remove(pair.Key);
                }
                else
                {
                    Weapon.Stats weaponStats = weapon.GetStats();
                    affectedTargets[pair.Key] = weaponStats.cooldown * owner.Stats.cooldown;
                    GetDamage();
                    if (pair.Key != null && pair.Key.CurrentEnemyState != EnemyStats.EnemyState.IsDead) pair.Key.TakeDamage(damageAmount, transform.position, isCrit, weaponStats.knockback);
                }
            }
        }
    }

    void OnTriggerEnter(Collider collidedObj)
    {
        if (collidedObj.TryGetComponent(out EnemyStats es))
        {
            if (!affectedTargets.ContainsKey(es))
            {
                // Add to the list if not yet included
                affectedTargets.Add(es, 0);
            }
            else
            {
                // Remove from list
                if (targetsToUnaffect.Contains(es)) targetsToUnaffect.Remove(es);
            }
        }
    }

    void OnTriggerExit(Collider collidedObj)
    {
        if (collidedObj.TryGetComponent(out EnemyStats es))
        {
            // Stopping when enemies leave the collider
            if (affectedTargets.ContainsKey(es)) { 
                targetsToUnaffect.Add(es);
            }
        }
    }
}
