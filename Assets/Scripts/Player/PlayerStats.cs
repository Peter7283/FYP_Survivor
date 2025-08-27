using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerStats : MonoBehaviour, IPlayerDamageable
{
    [Header("Experience/Level")]
    private float collectedExp = 0;
    private int playerLevel = 1;
    public float totalExp = 0;
    float exp;
    public float CurrentExp
    {
        get { return exp; }
        set
        {
            if (exp != value)
            {
                exp = value;
                UpdateExpBar();
            }
        }
    }

    [Header("UI")]
    [SerializeField] UIStatsDisplay statsUI;
    [SerializeField] ExpBar expBar;
    public TMP_Text LevelText;
    public Image HealthBar;

    CharacterData characterData;
    [SerializeField] CharacterData.Stats playerStats;

    public CharacterData.Stats Stats
    {
        get { return playerStats;  }
        set { playerStats = value; }
    }

    public enum PlayerState
    {
        Normal,
        IsDead,
        IsWin
    }

    [SerializeField] AudioClip hurtSFX;

    public PlayerState playerState { get; private set; }
    float health;
    float currentDMG;

    PlayerMovement movement;

    // Automatically update the hp bar when health is changed
    public float CurrentHP
    {
        get { return health; }
        set {
            if (health != value) {
                health = value;
                UpdateHPBar();
            }
        }
    }

    [Header("IFrames")]
    float currentiFrames;
    private float maxiFrames = 1f;

    private Animator animator;
    private void Awake()
    {
        CurrentHP = Stats.maxHp;
        CurrentExp = 0;
        playerState = PlayerState.Normal;
        movement = GetComponent<PlayerMovement>();
        animator = GetComponentInChildren<Animator>(); // Cache Animator
    }

    void Start()
    {
        UpdateExpBar();
        UpdateLevelText();
        UpdateHPBar();
    }

    private void Update()
    {
        currentiFrames = Mathf.Max(currentiFrames - Time.deltaTime, 0);
    }
        
    public void Heal(float healAmount)
    {
        CurrentHP = Mathf.Min(CurrentHP + healAmount, Stats.maxHp);
    }

    public void TakeDamage(float dmg)
    {
        if (currentiFrames > 0) return;

        CurrentHP -= Mathf.Max(0, dmg - playerStats.defence);
        currentiFrames = maxiFrames;

        if (hurtSFX)
        {
            AudioSource.PlayClipAtPoint(hurtSFX, transform.position, 2f);
        }

        if (CurrentHP <= 0)
        {
            playerState = PlayerState.IsDead;
            movement.enabled = false;
            if (animator != null) {
                StartCoroutine(DieWithAnimation());
            }
            else { 
                Die(); 
            }
        }
    }

    void UpdateHPBar()
    {
        HealthBar.fillAmount = (float)CurrentHP/Stats.maxHp;
    }

    private IEnumerator DieWithAnimation()
    {
        // Set isDead to trigger death animation
        Debug.Log("Player died: Setting isDead to true");
        animator.SetBool("isDead", true);

        // Wait for the death animation to complete
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        yield return new WaitForSeconds(3);

        // Call GameOver after animation
        if (!GameManager.instance.IsGameOver)
        {
            GameManager.instance.GameOver("Player has died");
        }
    }

    private void Die()
    {
        // Call GameOver after animation
        if (!GameManager.instance.IsGameOver)
        {
            GameManager.instance.GameOver("Player has died");
        }
    }

    public void PrincessDead()
    {
        playerState = PlayerState.IsDead;
    }

    public void Win()
    {
        playerState = PlayerState.IsWin;
        movement.enabled = false;
        StartCoroutine(WinWithAnimation());
    }

    private IEnumerator WinWithAnimation()
    {
        if (!animator) yield return null;

        animator.SetBool("isWin", true);
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            
        yield return new WaitForSeconds(3f);
        GameManager.instance.DisplayWin();
    }

    // EXP related
    #region EXP RELATED STUFF
    public void GainExp(int amount)
    {   
        collectedExp += Mathf.FloorToInt(amount * Stats.expGains);
        totalExp += Mathf.FloorToInt(amount * Stats.expGains);
        LevelUpChecker();
    }

    void LevelUpChecker()
    {
        int expRequired = CalculateExpCap();

        if (collectedExp + CurrentExp >= expRequired)
        {
            collectedExp -= expRequired - CurrentExp;
            playerLevel++;
            CurrentExp = 0;
            UpdateLevelText();
            LevelUp();

            if (CurrentExp >= expRequired) LevelUpChecker();
        }
        else
        {
            CurrentExp += collectedExp;
            collectedExp = 0;
        }
    }

    void LevelUp()
    {
        GameManager.instance.StartLevelUp();
    }

    public void RecalculateStats()
    {
        statsUI.UpdateStatsField();
    }

    void UpdateExpBar()
    {
        expBar.UpdateExpUI(CalculateExpCap(), CurrentExp);
    }

    void UpdateLevelText()
    {
        LevelText.text = "LV " + playerLevel.ToString();
    }

    private int CalculateExpCap()
    {
        int expCap;
        if (playerLevel < 20)
        {
            expCap = playerLevel * 5;
        }
        else if (playerLevel < 40)
        {
            expCap = 95 + (playerLevel - 19) * 8;
        }
        else
        {
            expCap = 255 + (playerLevel - 39) * 12;
        }
        return expCap;
    }
    #endregion
}
