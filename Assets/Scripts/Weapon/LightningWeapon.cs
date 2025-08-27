using UnityEngine;

public class LightningWeapon : ProjectileWeapon
{
    protected override void Start()
    {
        base.Start();
    }

    protected override bool Attack(int attackCount = 1)
    {
        // Check for prefab
        if (!currentStats.hitEffect)
        {
            currentCooldown = currentStats.cooldown;
            return false;
        }

        if (!CanAttack()) return false;

        // Fire the weapon and refresh the enemy lists
        if (currentCooldown <= 0) { 
            currentCooldown += currentStats.cooldown;
            currentAttackCount = attackCount;
        }

        // Find an enemy to target
        EnemyStats targetEnemy = Finder.instance.GetRandomEnemy();
        if (targetEnemy)
        {
            GetDamage();
            DamageArea(targetEnemy.transform.position, currentStats.area, damageAmount, isCrit);
            Instantiate(currentStats.hitEffect, targetEnemy.transform.position, Quaternion.identity);
        }

        if (attackCount > 0) {
            currentAttackCount = attackCount - 1;
            currentAttackInterval = currentStats.projectileInterval;

            if (attackCount == 0)
            {
                AudioSource.PlayClipAtPoint(currentStats.hitSFX, transform.position, 0.6f);
            }
        }

        return true;
    }

    void DamageArea(Vector3 position, float radius, float damage, bool isCrit)
    {
        Collider[] targets = Physics.OverlapSphere(position, radius);
        foreach (Collider t in targets)
        {
            EnemyStats es = t.GetComponent<EnemyStats>();
            if (es) es.TakeDamage(damage, transform.position, isCrit);
        }
    }
}
