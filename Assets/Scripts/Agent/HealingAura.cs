using System.Collections.Generic;
using UnityEngine;

public class HealingAura : MonoBehaviour
{
    Dictionary<EnemyStats, float> affectedTargets = new();
    List<EnemyStats> targetsToUnaffect = new();

    PlayerStats player;
    float playerTime = 0;

    private void Start()
    {
        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y - 0.5f, transform.localPosition.z);
    }

    void Update()
    {
        // Heal player as an aura
        if (player != null)
        {
            playerTime -= Time.deltaTime;
            if (playerTime <= 0)
            {
                player.Heal(2);
                playerTime = 3;
            }
        }

        // Damage enemy as an aura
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
                    affectedTargets[pair.Key] = 3;
                    if (pair.Key != null) pair.Key.TakeDamage(2, transform.position, false, 0);
                }
            }
        }
    }

    void OnTriggerEnter(Collider collidedObj)
    {
        if (collidedObj.TryGetComponent(out EnemyStats es))
        {
            if (!affectedTargets.ContainsKey(es)) { affectedTargets.Add(es, 0); }
            else { 
                if (targetsToUnaffect.Contains(es)) targetsToUnaffect.Remove(es); 
            }
        }

        if (collidedObj.TryGetComponent(out PlayerStats ps)) {
            player = ps;
        }
                
    }

    void OnTriggerExit(Collider collidedObj)
    {
        if (collidedObj.TryGetComponent(out EnemyStats es))
        {
            // Stopping when enemies leave the collider
            if (affectedTargets.ContainsKey(es)) targetsToUnaffect.Add(es);
        }

        if (collidedObj.TryGetComponent(out PlayerStats ps))
        {
            player = null;
        }
    }
}
