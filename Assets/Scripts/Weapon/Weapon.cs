using Unity.VisualScripting;
using UnityEngine;

public abstract class Weapon : PlayerItems
{
    [System.Serializable]
    public class Stats: GeneralData
    {
        public Projectile projectilePrefab;
        public Aura auraPrefab;
        public ParticleSystem hitEffect;
        public AudioClip hitSFX;
        public Rect spawnOffsets;

        [Header("Values")]
        // Determines how long they last before despawning. 0 = infinite
        public float lifeSpan;
        public float damageBonus, damageVarience, area, speed, cooldown, projectileInterval, knockback;
        public int number, pierce, rebound;

        public float GetDamage()
        {
            return Random.Range(0, damageVarience);
        }
    }

    protected Stats currentStats;
    public WeaponData weaponData;
    public AudioSource weaponAudioSource;

    protected float currentCooldown;
    protected PlayerMovement playerMovement;

    public virtual void Initialize(WeaponData weaponData)
    {
        base.Initialize(weaponData);
        this.weaponData = weaponData;
        currentStats = weaponData.baseStats;
        playerMovement = FindAnyObjectByType<PlayerMovement>();
        ActivateCoolDown();
    }

    protected virtual void Awake()
    {
        if (weaponData) currentStats = weaponData.baseStats;
    }

    protected virtual void Start()
    {
        if (weaponData) Initialize(weaponData);
    }

    protected virtual void Update()
    {
        currentCooldown -= Time.deltaTime;
        if (currentCooldown <= 0f)
        {
            Attack(currentStats.number + owner.Stats.amount);
        }
    }

    public virtual bool CanAttack()
    {
        return currentCooldown <= 0;
    }

    protected virtual bool Attack(int attackCount = 1)
    {
        if (!CanAttack()) return false;

        currentCooldown += currentStats.cooldown;
        return true;
    }

    float GetWeaponDamage()
    {
        return currentStats.GetDamage() + (owner.Stats.baseDamage * currentStats.damageBonus);
    }

    public virtual void GetActualDamage(out float damage, out bool isCrit)
    {
        float wouldCrit = Random.value;

        if (wouldCrit < owner.Stats.critChance)
        {
            isCrit = true;
            damage = GetWeaponDamage() * owner.Stats.critDamage;
        }
        else
        {
            isCrit = false;
            damage = GetWeaponDamage();
        }
    }

    public virtual float GetArea()
    {
        // Adding since it changes transform.scale property (e.g. x1 -> x1.5, add 0.5)
        return currentStats.area + owner.Stats.area;
    }

    public virtual bool ActivateCoolDown(bool strict = false)
    {
        // "Strict" parameter refers to cooldown must be below zero
        if (strict && currentCooldown > 0) return false;

        float actualCooldown = currentStats.cooldown * Owner.Stats.cooldown;
        
        currentCooldown = Mathf.Min(actualCooldown, currentCooldown + actualCooldown);
        return true;
    }

    public virtual Stats GetStats() { return  currentStats; }
}
