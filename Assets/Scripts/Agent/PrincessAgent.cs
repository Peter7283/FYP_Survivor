using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class PrincessAgent : Agent, IPlayerDamageable
{
    Rigidbody rb;
    public PlayerStats player;
    [SerializeField] PrincessCollector collector;

    [SerializeField]
    private Vector2 arenaSize;
    public bool isdead { get; private set; }

    public enum MoveOption {
        Static,
        Training,
        Model,
        Algorithm
    }
    public MoveOption princessMoveOption = MoveOption.Training;

    int exp = 0;
    bool hasLowHealthOnce, hasTooFarOnce = false;

    [Min(0)] public float maxHP;
    float health;
    // Automatically update the hp bar when health is changed
    public float CurrentHP
    {
        get { return health; }
        set
        {
            if (health != value)
            {
                health = value;
                UpdateHPBar();
            }
        }
    }
    
    [Header("IFrames")]
    float currentiFrames;
    float maxiFrames = 2f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        player = FindAnyObjectByType<PlayerStats>();

        isdead = false;
        CurrentHP = maxHP;
        UpdateHPBar();
        StartCoroutine(HealCoroutine());
    }

    private void Update()
    {
        currentiFrames = Mathf.Max(currentiFrames - Time.deltaTime, 0);
    }

    //Vector3 testdirection;
    private void FixedUpdate()
    {
        //if (MaxStep != 0) AddReward(-1 / MaxStep);

        //if close to player
        if ((transform.localPosition - player.transform.localPosition).magnitude < 2f) {
            AddReward(0.05f); 
        }

        /*
        timer -= Time.deltaTime;
        if (timer < 0) {
            timer = 2;
            testdirection = new Vector3(Random.Range(-2, 2), 0, Random.Range(-2, 2)).normalized;
        }
        
        player.transform.localPosition += Time.deltaTime * 1.5f * testdirection;
        */

        switch (princessMoveOption)
        {
            case MoveOption.Static:
                break;
            case MoveOption.Training:
                Move();
                break;
            case MoveOption.Model:
                Move();
                break;
            case MoveOption.Algorithm:
                AlgoMove();
                break;
        }
    }

    public float moveSpeed = 2;
    float moveRotate, moveForward;
    void Move()
    {
        if (isdead) return;

        rb.MovePosition(transform.position + moveForward * moveSpeed * Time.deltaTime * transform.forward);
        transform.Rotate(0f, moveRotate * moveSpeed, 0f, Space.Self);

        if (!hasTooFarOnce && Vector3.Distance(transform.position, player.transform.position) > 20)
        {
            hasTooFarOnce = true;
            GenerateDialogue("Generate one line of dialogue as The Princess with this scenario: The Princess is too far away from the Player", 
                "Player, where are you?");
        }
    }

    async void GenerateDialogue(string prompt, string backUpText = "")
    {
        string response = await GameManager.instance.AskChatGPT(prompt, backUpText);
        GameManager.instance.PopUpDialogue(response);
    }

    float timer;
    Vector3 currentDir;
    Vector3 GetDirection(Vector3 currentDirection)
    {
        var distanceToPlayer = (transform.position - player.transform.position).magnitude;
        CollectibleItems nearestItem = Finder.instance.GetNearestItems(transform.position);

        if (distanceToPlayer > 8) return (player.transform.position - transform.position);

        if (nearestItem == null)
        {
            if (timer < 0)
            {
                timer = 3;
                return new(Random.Range(-1, 1), 0, Random.Range(-1, 1));
            }
            else return currentDirection;
        }
        else
        {
            return (nearestItem.transform.position - transform.position);
        }
    }
    void AlgoMove()
    {
        timer -= Time.deltaTime;

        currentDir = GetDirection(currentDir);
        currentDir.Normalize();
        transform.position += Time.deltaTime * moveSpeed * currentDir;

        // Rotate player obj to face towards the direction
        if (currentDir != Vector3.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(currentDir);
            transform.rotation = Quaternion.Lerp(transform.rotation, toRotation, Time.deltaTime * 6);
        }
    }

    public void Heal(float healAmount)
    {
        CurrentHP = Mathf.Min(CurrentHP + healAmount, maxHP);
    }

    IEnumerator HealCoroutine()
    {
        yield return new WaitForSeconds(3f);
        // Heal amount every 3 seconds
        Heal(2);
    }

    #region AGENT TRAINING STUFF
    float actionReceived;

    [SerializeField]
    private GameObject[] prefabsToSpawn;
    private int numberToSpawn = 2;
    [SerializeField]
    private EnemyMovement Enemy;
    [SerializeField]
    private PlayerStats playerObj;
    private Transform envObj;
    [SerializeField]
    private MeshRenderer floorMesh;
    public override void Initialize()
    {
        rb = GetComponent<Rigidbody>();
        CurrentHP = maxHP;
    }

    private List<GameObject> spawnedObjs = new();
    public override void OnEpisodeBegin()
    {
        if (princessMoveOption != MoveOption.Training) return;
        moveForward = moveRotate = 0;

        RemoveObjects();
        actionReceived = 0;
        
        envObj = transform.parent;
        transform.localPosition = new Vector3(Random.Range(-5f, 5f), 0.5f, Random.Range(-5f, 5f));

        if (prefabsToSpawn.Length == 0) return;

        SpawnObjects(numberToSpawn, prefabsToSpawn[0]);
        SpawnObjects(2, prefabsToSpawn[1]);
        SpawnObjects(1, prefabsToSpawn[2]);
        SpawnPlayer();
    }

    private void SpawnObjects(int number, GameObject SpawnObject)
    {
        for (int i = 0; i < number; i++) {
            Vector3 spawnPosition = envObj.transform.position;
            GameObject go = Instantiate(SpawnObject, spawnPosition, Quaternion.identity);
            go.transform.parent = envObj;

            Vector3 spawnPos = new(Random.Range(-8f, 8f), 0.5f, Random.Range(-8f, 8f));
            
            while (Vector3.Distance(spawnPos, transform.localPosition) < 1f)
            {
                spawnPos = new(Random.Range(-8f, 8f), 0.5f, Random.Range(-8f, 8f));
            }

            go.transform.localPosition = spawnPos;

            spawnedObjs.Add(go);
        }
    }
    private void SpawnEnemies(int number)
    {
        Vector3 spawnPosition = envObj.transform.position;
        for (int i = 0; i < number; i++)
        {
            int spawnCounter = 0;
            EnemyMovement go = Instantiate(Enemy, spawnPosition, Quaternion.identity);
            go.transform.parent = envObj;
            Vector3 spawnPos = new(Random.Range(-5, 5), 0.5f, Random.Range(-5, 5));

            for (int j = 0; j < spawnedObjs.Count; j++)
            {
                if (spawnCounter < 10)
                {
                    if (IsOverlap(spawnPos, spawnedObjs[j].transform.localPosition, 2.5f) || IsOverlap(spawnPos, transform.localPosition, 2f))
                    {
                        spawnPos = new(Random.Range(-5, 5), 0.5f, Random.Range(-5, 5));
                        j--;
                    }
                    spawnCounter++;
                }
                else j = spawnedObjs.Count;
            }
            go.transform.localPosition = spawnPos;
            go.SetTarget(transform);
        }
    }
    private void SpawnPlayer()
    {
        Vector3 spawnPosition = envObj.transform.position;

        if (!player)
        {
            player = Instantiate(playerObj, spawnPosition, Quaternion.identity);
            player.transform.parent = envObj;
        }
        Vector3 spawnPos = new(Random.Range(-4, 4), 0.5f, Random.Range(-4, 4));

        while (Vector3.Distance(spawnPos, transform.localPosition) < 1f)
        {
            spawnPos = new(Random.Range(-4f, 4f), 0.5f, Random.Range(-4f, 4f));
        }

        player.transform.localPosition = spawnPos;
    }

    private bool IsOverlap(Vector3 newObj, Vector3 existedObj, float minDistance)
    {
        return (Vector3.Distance(newObj, existedObj) <= minDistance);
    }

    private void RemoveObjects()
    {
        foreach (GameObject objs in spawnedObjs)
        {
            if (objs.transform.parent == transform.parent) Destroy(objs);
        }

        spawnedObjs.Clear();
    }

    private CollectibleItems ObtainObjects()
    {
        CollectibleItems[] allItems = FindObjectsByType<CollectibleItems>(FindObjectsSortMode.None);
        
        if (allItems.Length == 0) return null;

        var highestItem = allItems[0];
        float highest = 0;

        foreach (CollectibleItems item in allItems)
        {
            if (item.rewardValue > highest && item.transform.parent == transform.parent)
            {
                highest = item.rewardValue;
                highestItem = item;
            }
        }
        return highestItem;
    }

    // normalizedValue = (currentValue - minValue)/(maxValue - minValue)
    public override void CollectObservations(VectorSensor sensor)
    {
        // Player position
        if (player) 
        {
            sensor.AddObservation((player.transform.localPosition.x - -arenaSize.x) / (arenaSize.x - -arenaSize.x));
            sensor.AddObservation((player.transform.localPosition.z - -arenaSize.y) / (arenaSize.y - -arenaSize.y));
        }
        else
        {
            sensor.AddObservation(0);
            sensor.AddObservation(0);
        }

        // Self position, normalizating
        sensor.AddObservation((this.transform.localPosition.x - -arenaSize.x) / (arenaSize.x - -arenaSize.x));
        sensor.AddObservation((this.transform.localPosition.z - -arenaSize.y) / (arenaSize.y - -arenaSize.y));

        // Item with the highest value
        CollectibleItems highestItem = ObtainObjects();
        
        if (highestItem != null)
        {
            sensor.AddObservation((highestItem.transform.localPosition.x - -arenaSize.x) / (arenaSize.x - -arenaSize.x));
            sensor.AddObservation((highestItem.transform.localPosition.z - -arenaSize.y) / (arenaSize.y - -arenaSize.y));
        }
        else
        {
            sensor.AddObservation(0);
            sensor.AddObservation(0);
        }
        
        // Current Health
        sensor.AddObservation(maxHP > 0 ? (CurrentHP/maxHP) : 0);

        // Current exp count
        float maxExp = Finder.instance ? Finder.instance.maxValue : numberToSpawn;
        sensor.AddObservation(maxExp > 0 ? (exp / maxExp) : 1);

    }
    
    // Get input from agent
    public override void OnActionReceived(ActionBuffers actions)
    {
        moveRotate = actions.ContinuousActions[0];
        moveForward = actions.ContinuousActions[1];
        
        actionReceived++;

        /*
        if (actionReceived == (int)MaxStep / 2) SpawnObjects(1, prefabsToSpawn[3]);

        if (actionReceived > MaxStep - 2)
        {
            if (floorMesh) floorMesh.material.color = Color.white;
        }
        */
    }

    // Override agent behavior with player controls
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        ActionSegment<float> continuousActions = actionsOut.ContinuousActions;
        continuousActions[0] = Input.GetAxis("Horizontal");
        continuousActions[1] = Input.GetAxis("Vertical");
    }

    public void RewardAgent(float rewardValue, bool isEnd, bool isTimed)
    {
        // Visualization
        if (floorMesh && isEnd)
        {
            floorMesh.material.color = rewardValue >= 0 ? Color.green : Color.red;
        }

        AddReward(rewardValue);
        if (isEnd && princessMoveOption == MoveOption.Training)
        {
            if (isTimed)
            {
                float timedReward = actionReceived < MaxStep ? (MaxStep - actionReceived) * (1/MaxStep) : 0;
                AddReward(timedReward);
            }

            Debug.Log("Total reward = " + GetCumulativeReward());
            EndEpisode();
        }
    }
    #endregion

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out CollectibleItems item))
        {
            Heal(item.healthAmount);
            exp += item.expValue;
            if (item.healthAmount > 0) AddReward(CurrentHP < maxHP ? 1.5f : 0.5f);
            AddReward(item.rewardValue);

            //if (!collector.gameObject.activeSelf) item.SetTarget(transform, player, 10, 0.5f);
            item.Collect();

            /*
            spawnedObjs.Remove(other.gameObject);
            
            if (exp >= numberToSpawn) {
                RewardAgent(+0f, false, false);
            }
            */
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            RewardAgent(-1f, true, false);
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            RewardAgent(-1f, false, false);
        }
    }

    public Image HealthBar;
    void UpdateHPBar()
    {
        HealthBar.fillAmount = (float) CurrentHP / maxHP;
    }

    public void TakeDamage(float damage)
    {
        if (currentiFrames > 0) return;

        currentiFrames = maxiFrames;
        CurrentHP -= (damage);

        if (!hasLowHealthOnce && CurrentHP < 10f)
        {
            hasLowHealthOnce = true;
            GenerateDialogue("Generate one line of dialogue as The Princess with this scenario: The Princess health is too low",
                "Help me! I am surrounded by enemies!");
        }

        if (CurrentHP < 0f)
        {
            RewardAgent(-2, true, false);
            if (princessMoveOption != MoveOption.Training) {
                player.PrincessDead();
                StartCoroutine(DieWithAnimation());
            }
        }
    }

    private IEnumerator DieWithAnimation()
    {
        isdead = true;
        yield return new WaitForSeconds(3);

        // Call GameOver after animation
        if (!GameManager.instance.IsGameOver)
        {
            GameManager.instance.GameOver("The princess has died");
        }
    }
}