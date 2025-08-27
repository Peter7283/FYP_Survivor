using UnityEngine;

public class ProjectileWeapon : Weapon
{
    protected float currentAttackInterval;
    protected int currentAttackCount;

    protected float damageAmount;
    protected bool isCrit;

    public void GetDamage()
    {
        GetActualDamage(out damageAmount, out isCrit);
    }

    protected override void Update()
    {
        base.Update();

        if (currentAttackInterval > 0)
        {
            currentAttackInterval -= Time.deltaTime;
            if (currentAttackInterval <= 0) Attack(currentAttackCount);
        }
    }

    public override bool CanAttack()
    {
        if (currentAttackCount > 0) return true;
        return base.CanAttack();
    }

    protected override bool Attack(int attackCount = 1)
    {
        if (!currentStats.projectilePrefab)
        {
            Debug.LogWarning("No prefab has been set.");
            ActivateCoolDown(true);
            return false;
        }

        if (!CanAttack()) return false;


        Projectile projectilePrefab = Instantiate(currentStats.projectilePrefab, owner.transform.position + GetSpawnOffSet(), Quaternion.identity);

        projectilePrefab.weapon = this;
        projectilePrefab.owner = owner;

        ActivateCoolDown(true);
        attackCount--;

        if (attackCount > 0)
        {
            currentAttackCount = attackCount;
            currentAttackInterval = weaponData.baseStats.projectileInterval;
        }

        return true;
    }

    Vector3 GetSpawnOffSet()
    {
        return new Vector3(
            Random.Range(currentStats.spawnOffsets.xMin, currentStats.spawnOffsets.xMax),
            0,
            Random.Range(currentStats.spawnOffsets.yMin, currentStats.spawnOffsets.yMax)
        );
    }
}
