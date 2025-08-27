using Unity.VisualScripting;
//using UnityEditor.UI;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : WeaponEffects
{
    public enum ShootProperties {
        shootAtTarget,
        shootRandomly,
        shootForward,
        none
    }
    public ShootProperties shootProperties = ShootProperties.shootAtTarget;

    public Vector3 rotationSpeed = Vector3.zero;

    protected Rigidbody rb;
    protected int projectilePierce;
    protected Vector3 projectileDirection;
    protected AudioSource projectileAudioSource;

    Weapon.Stats projectileStats;
    
    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody>();
        projectileStats = weapon.GetStats();
        projectilePierce = projectileStats.pierce;
        GetDamage();

        projectileAudioSource = GetComponentInChildren<AudioSource>();

        // Dynamic 
        if (!rb.isKinematic)
        {
            rb.angularVelocity = rotationSpeed;
            rb.linearVelocity = transform.right * projectileStats.speed;
        }

        // Destroy after x seconds if a lifespan is specified
        if (projectileStats.lifeSpan > 0 ) Destroy(gameObject, projectileStats.lifeSpan);

        HandleInitialAim();
    }

    void HandleInitialAim()
    {
        switch (shootProperties) {
            case ShootProperties.shootAtTarget:
                HandleAutoAim();
                SetDirection();
                break;
            case ShootProperties.shootRandomly:
                projectileDirection = new Vector3(Random.value, 0, Random.value).normalized;
                break;
            case ShootProperties.shootForward:
                projectileDirection = weapon.Owner.transform.forward;
                break;
            case ShootProperties.none:
                break;
        }

        projectileDirection.Normalize();
    }

    protected EnemyStats targetEnemy;
    public virtual void HandleAutoAim()
    {
        // Can override for something like target enemy with the most health
        targetEnemy = Finder.instance.GetNearestEnemy(transform.position);
    }
    
    void SetDirection()
    {
        if (shootProperties != ShootProperties.shootAtTarget) return;

        if (targetEnemy != null && targetEnemy.CurrentEnemyState != EnemyStats.EnemyState.IsDead) projectileDirection = targetEnemy.transform.position - transform.position;

        projectileDirection.y = 0;
        projectileDirection.Normalize();
    }

    protected virtual void FixedUpdate()
    {
        if (rb.isKinematic)
        {
            SetDirection();
            transform.position += Time.fixedDeltaTime * projectileStats.speed * projectileDirection;

            if (projectileDirection != Vector3.zero)
            {
                Quaternion toRotation = Quaternion.LookRotation(projectileDirection, Vector3.up);
                transform.rotation = toRotation;
            }
        }
    }

    protected virtual void OnTriggerEnter(Collider collidedObj)
    {
        if (collidedObj.gameObject.TryGetComponent(out EnemyStats es))
        {
            // Don't hit a "dead" enemy
            if (es.CurrentEnemyState == EnemyStats.EnemyState.IsDead) return;

            // Play SFX
            projectileAudioSource.Play();
            projectileAudioSource.transform.parent = null;
            es.TakeDamage(damageAmount, transform.position, isCrit, projectileStats.knockback);
            projectilePierce--;
        }

        if (projectilePierce <= 0) Destroy(gameObject);
    }
}
