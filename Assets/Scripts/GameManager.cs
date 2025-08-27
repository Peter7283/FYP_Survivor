using System;
using System.Collections;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [SerializeField] Terrain[] availableTerrainLevels;
    
    // State-based
    public enum GameState {
        Gameplay,
        Paused,
        Boss,
        Levelup,
        Win,
        GameOver
    }

    public enum WinCondition { 
        AllWaveCompleted,
        TimeLimitReached
    }

    private WinCondition winCondition = WinCondition.TimeLimitReached;
    bool isWin = false;

    public GameState CurrentState;
    [NonSerialized] public GameState PreviousState;
    public bool IsGameOver { get { return CurrentState == GameState.GameOver; } }
    public bool IsChoosingUpgrade { get { return CurrentState == GameState.Levelup; } }

    [Header("UI")]
    public GameObject pauseScreen;
    public GameObject gameOverScreen;
    public GameObject WinScreen;
    public GameObject levelUpScreen;
    public Animator levelUpAnimator;
    public GameObject mobileControlKeys;
    [SerializeField] DialogueManager dialogueManager;

    [Header("Damage Pop ups")]
    public GameObject floatingText;
    public Canvas damageTextCanvas;
    public float textFontSize = 20;
    public Camera referenceCamera;

    public GameObject playerObject;

    void Awake()
    {
        if (instance == null) 
        { 
            instance = this; 
        }
        else 
        { 
            Debug.LogWarning("Delete" + this + "Extra"); 
        }

        DisableScreen();

        if (Application.isMobilePlatform)
        {
            mobileControlKeys.SetActive(true);
        }
    }

    [Header("Others")]
    [SerializeField] ChatgptManager chatgptManager;
    public async Task<string> AskChatGPT(string prompt, string backupText = "")
    {
        return await chatgptManager.GetResponse(prompt, backupText);
    }

    public void PopUpDialogue(string text)
    {
        if (dialogueManager != null)
        {
            dialogueManager.PlayDialogue(text);
        }
    }

    private void Start()
    {
        // Initialize terrain (grass, snow)
        int terrainToUse = Random.Range(0, availableTerrainLevels.Length);

        for (int i = 0; i < availableTerrainLevels.Length; i++)
        {
            availableTerrainLevels[i].gameObject.SetActive(i == terrainToUse);
        }
    }

    // Timer 
    [Header("Timer")]
    [SerializeField] TMP_Text Timertext;
    float inGameTimer;
    public float timeLimit;

    void Update()
    {
        inGameTimer += Time.deltaTime; 
        UpdateTimerDisplay();
        HandleGameState();
        
        if (inGameTimer >= timeLimit && winCondition == WinCondition.TimeLimitReached && CurrentState != GameState.Win)
        {
            SpawnManager.instance.enabled = false;
            ChangeGameState(GameState.Win);
        }
    }

    public float GetInGameTime() { return inGameTimer; }

    void HandleGameState()
    {
        switch (CurrentState)
        {
            case GameState.Gameplay:
                CheckInput();
                break;

            case GameState.Paused:
                CheckInput();
                break;

            case GameState.Win:
                if (!IsGameOver && !isWin) PreWin();
                break;

            case GameState.GameOver:
                break;

            case GameState.Boss:
                break;

            case GameState.Levelup:
                break;

            default:
                Debug.Log("This state doesn't exist");
                break;
        }
    }

    // Create floating text
    IEnumerator GenerateFloatTextCoroutine(string text, Transform target, bool isCrit, float duration = 1f, float speed = 1f)
    {
        Vector3 spawnOffset = new(0, 2, 0);
        GameObject damagePopUpObject = Instantiate(floatingText, target.position + spawnOffset, Quaternion.identity, target);
        RectTransform rect = damagePopUpObject.GetComponent<RectTransform>();
        TextMeshPro tmPro = damagePopUpObject.GetComponent<TextMeshPro>();

        tmPro.text = text;
        tmPro.horizontalAlignment = HorizontalAlignmentOptions.Center;
        tmPro.verticalAlignment = VerticalAlignmentOptions.Middle;
        tmPro.fontSize = textFontSize;
        if (isCrit)
        {
            tmPro.color = Color.magenta;
        }

        Destroy(damagePopUpObject, duration);

        WaitForEndOfFrame w = new();
        float t = 0;
        float yOffSet = 0;
        Vector3 previousPosition = target.position;

        while (t < duration) {

            if (!rect) break;

            // Fade text
            tmPro.color = new Color(tmPro.color.r, tmPro.color.g, tmPro.color.b, 1-t/duration);

            // Save position
            if (target) previousPosition = target.position;

            // Move text upwards
            yOffSet += speed * Time.deltaTime;
            rect.position = previousPosition + new Vector3(0, yOffSet);

            // Wait for the frame
            yield return w;
            t += Time.deltaTime;
        }
    }

    public static void GenerateFloatingText(string text, Transform target, bool isCrit, float duration = 1f, float speed = 1f)
    {
        if (!instance.damageTextCanvas) return;
        if (!instance.referenceCamera) instance.referenceCamera = Camera.main;

        instance.StartCoroutine(instance.GenerateFloatTextCoroutine(text, target, isCrit, duration, speed));
    }

    public void ChangeGameState(GameState newState) {
        PreviousState = CurrentState;
        CurrentState = newState;
    }

    public void PauseGame() {
        if (CurrentState == GameState.Paused) return;
        
        ChangeGameState(GameState.Paused);
        pauseScreen.SetActive(true);
        Time.timeScale = 0f;
        //Debug.Log("Game is paused");
    }

    public void ResumeGame() {
        if (CurrentState != GameState.Paused) return;

        ChangeGameState(PreviousState);
        pauseScreen.SetActive(false);
        Time.timeScale = 1f;
        //Debug.Log("Game is resumed");
    }

    void CheckInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (CurrentState == GameState.Paused)
            {
                ResumeGame();
            }
            else 
            {
                PauseGame();
            }
        }
    }

    void DisableScreen()
    {
        pauseScreen.SetActive(false);
        gameOverScreen.SetActive(false);
        levelUpScreen.SetActive(false);
        WinScreen.SetActive(false);
    }

    [SerializeField] TMP_Text gameOverText;
    string gameoverMessage;

    public void GameOver(string gameoverReason)
    {
        Time.timeScale = 0f;
        gameoverMessage = gameoverReason;
        ChangeGameState(GameState.GameOver);
        DisplayGameOver();
    }

    public void AllWaveCompleted()
    {
        if (winCondition == WinCondition.AllWaveCompleted) ChangeGameState(GameState.Win);
    }
    void PreWin()
    {
        isWin = true;

        // Clean up enemies
        var allEnemies = FindObjectsByType<EnemyStats>(FindObjectsSortMode.None);
        foreach (var enemy in allEnemies)
        {
            if (enemy != null)
                enemy.KillWithoutDrops();
        }

        if (!playerObject.TryGetComponent<PlayerStats>(out var player))
        {
            Debug.LogWarning("PlayerStats not found on playerObject");
            DisplayWin();
        }

        // Animation
        player.Win();
    }

    public void DisplayWin()
    {
        Time.timeScale = 0f;
        DisplayWinScreen();
    }

    void DisplayGameOver()
    {
        gameOverScreen.SetActive(true);
        gameOverText.text = gameoverMessage;
    }

    void DisplayWinScreen()
    {
        WinScreen.SetActive(true);
    }

    int stackLevelUp;
    private bool startAnimation = true;
    public void StartLevelUp(int type = 1)
    {
        if (isWin) return;

        ChangeGameState(GameState.Levelup);
        if (levelUpScreen.activeSelf) stackLevelUp++;
        else {
            levelUpScreen.SetActive(true);
            StartCoroutine(StartLevelUpAnimation(type));
        }
    }
    IEnumerator StartLevelUpAnimation(int type = 1)
    {
        if (startAnimation)
        {
            levelUpAnimator.SetTrigger("Enter");
            startAnimation = false;
        }

        yield return new WaitForSeconds(0.50f);

        Time.timeScale = 0f;
        if (type == 1) playerObject.SendMessage("RemoveAndApplyUpgrades");
        else playerObject.SendMessage("RemoveAndApplyChest");
    }

    public void EndLevelUp()
    {
        StartCoroutine(EndLevelUpAnimation());
    }

    IEnumerator EndLevelUpAnimation()
    {
        Time.timeScale = 1;
        levelUpAnimator.SetTrigger("Exit");
        startAnimation = true;

        yield return new WaitForSeconds(0.50f);

        levelUpScreen.SetActive(false);
        ChangeGameState(GameState.Gameplay);

        if (stackLevelUp > 0)
        {
            stackLevelUp--;
            StartLevelUp();
        }
    }

    void UpdateTimerDisplay()
    {
        int Minutes = Mathf.FloorToInt(inGameTimer / 60);
        int Seconds = Mathf.FloorToInt(inGameTimer % 60);

        Timertext.text = string.Format("{0:00}:{1:00}", Minutes, Seconds);
    }
}