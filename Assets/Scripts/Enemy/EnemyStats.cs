using System;
using System.Collections;
using UnityEngine;

//[RequireComponent(typeof(Renderer))]
public class EnemyStats : MonoBehaviour
{
    // Get the values from the scriptable obj
    public EnemyScriptableObj enemyData;

    [NonSerialized] public float currentHP;
    [NonSerialized] public float currentDMG;
    [SerializeField] private bool doBossAnnouncement = false;

    // Static variable is shared across the whole class
    public static int enemyCount;

    [Header("Damage Feedback")]
    public Color damageFlashColor = new(0, 0, 0, 1);
    public float damageFlashDuration = 0.2f;
    public float deathFadeDuration = 3f;

    public enum EnemyState
    {
        IsMoving,
        IsAttacking,
        IsDead
    }
    public EnemyState CurrentEnemyState { get; private set; }

    Color originalColor;
    Renderer mr;
    EnemyMovement movement;
    Animator animator;

    // Awake is called before start
    private void Awake()
    {
        enemyCount++;
        currentHP = enemyData.MaxHP;
        currentDMG = enemyData.AttackDmg;
        CurrentEnemyState = EnemyState.IsMoving;
    }

    // Start is called before the first frame update
    protected virtual void Start() 
    {
        mr = GetComponent<Renderer>();
        originalColor = mr.material.color;
        movement = GetComponent<EnemyMovement>();

        if (doBossAnnouncement)
        {
            doBossAnnouncement = false;
            BossAnnouncement("Generate one line of dialogue as The Princess with this scenario: An enemy boss has spawned", 
                "A dangerous foe has arrived. We are going to defeat them!");
        }
    }

    async void BossAnnouncement(string prompt, string backUpText = "")
    {
        string response = await GameManager.instance.AskChatGPT(prompt, backUpText);
        GameManager.instance.PopUpDialogue(response);
    }

    // Update is called once per frame
    protected virtual void Update() 
    {
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out IPlayerDamageable playerDamageable) && currentHP > 0)
        {
            playerDamageable.TakeDamage(currentDMG);
            StartCoroutine(Attack());
        }
    }

    IEnumerator Attack()
    {
        if (CurrentEnemyState == EnemyState.IsMoving) CurrentEnemyState = EnemyState.IsAttacking;
        
        yield return new WaitForSeconds(2);

        if (CurrentEnemyState == EnemyState.IsAttacking) CurrentEnemyState = EnemyState.IsMoving;
    }

    public void TakeDamage(float dmg, Vector3 dmgSource, bool isCrit = false, float knockbackForce = 5f, float knockbackDuration = 0.2f)
    {
        // Don't damage further if it is already dead
        if (currentHP <= 0) return;

        GameManager.GenerateFloatingText(Mathf.FloorToInt(dmg).ToString(), transform, isCrit);
        currentHP -= dmg;
        StartCoroutine(DamageFlash());

        if (knockbackForce > 0) {
            Vector3 dir = transform.position - dmgSource;
            movement.Knockback(dir.normalized * knockbackForce, knockbackDuration);
        }

        if (currentHP <= 0) OnDeath();

    }

    // Makes the enemy to flash when taking damage
    IEnumerator DamageFlash()
    {
        mr.material.color = damageFlashColor;
        
        yield return new WaitForSeconds(damageFlashDuration);

        mr.material.color = originalColor;
    }

    public void OnDeath()
    {
        ItemDrop drops = GetComponent<ItemDrop>();
        if (drops) { 
            drops.isAcitve = true;
            drops.OnDeath();
        }

        CurrentEnemyState = EnemyState.IsDead;

        // Disable movement and collider to prevent further interactions
        if (movement != null) movement.enabled = false;

        StartCoroutine(KillFade());
    }

    public void KillWithoutDrops()
    {
        CurrentEnemyState = EnemyState.IsDead;

        // Disable movement and collider to prevent further interactions
        if (movement != null) movement.enabled = false;

        StartCoroutine(KillFade());
    }

    IEnumerator KillFade()
    {
        // Wait for the death animation to complete if Animator exists
        if (animator != null)
        {
            // Get the current state info (base layer, index 0)
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            // Wait for the length of the death animation
            // Assumes the death animation is playing when IsDead is set
            yield return new WaitForSeconds(stateInfo.length + 1f);
        }
        else
        {
            WaitForEndOfFrame w = new();

            float t = 0, originalAlpha = mr.material.color.a;

            while (t < deathFadeDuration)
            {
                yield return w;
                t += Time.deltaTime;

                // Slightly decrease the alpha of the material
                mr.material.color = new Color(mr.material.color.r, mr.material.color.g, mr.material.color.b, (1 - t / deathFadeDuration) * originalAlpha);
            }
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        enemyCount--;
    }
}
