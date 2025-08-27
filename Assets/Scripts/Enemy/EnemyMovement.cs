using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    protected PlayerStats thePlayer;
    protected PrincessAgent princess;
    protected Transform playerTransform;
    protected EnemyStats enemy;

    Renderer mr;

    Vector3 knockbackVelocity;
    float knockbackDuration;

    float currentSpeed;
    
    public float spawnYoffset;
    [SerializeField][Range(-1, 1)] int rotationOffset = 1;
    public enum OffScreenAction
    {
        none,
        respawnAgain,
        despawn
    }
    public OffScreenAction offScreenAction = OffScreenAction.despawn;

    public enum ChaseAfter
    {
        GreenPlayer,
        Princess,
        Random,
        None,
    }
    public ChaseAfter chaseAfter = ChaseAfter.GreenPlayer;

    protected bool IsSpawnedOffScreen = false;

    protected virtual void Start()
    {
        transform.position = new Vector3(transform.position.x, spawnYoffset, transform.position.z);

        enemy = GetComponent<EnemyStats>();
        mr = GetComponent<Renderer>();

        thePlayer = FindAnyObjectByType<PlayerStats>();
        princess = FindAnyObjectByType<PrincessAgent>();

        switch (chaseAfter) {
            case ChaseAfter.GreenPlayer:
                playerTransform = thePlayer.gameObject.transform;
                break;

            case ChaseAfter.Princess:
                playerTransform = princess.gameObject.transform;
                if (playerTransform == null)
                {
                    playerTransform = thePlayer.gameObject.transform;
                }
                break;

            case ChaseAfter.Random:
                int pickone = Random.Range(0, 2);
                if (pickone == 0 && princess != null) 
                {
                    playerTransform = princess.gameObject.transform; 
                }
                else 
                { 
                    playerTransform = thePlayer.gameObject.transform; 
                }
                break;

            case ChaseAfter.None:
                break;
        }

        currentSpeed = enemy.enemyData.MovementSpeed;
        // True if it is not visible at the beginning
        IsSpawnedOffScreen = !mr.isVisible;     
    }

    public void SetTarget(Transform target)
    {
        playerTransform = target;
    }

    protected virtual void Update()
    {
        Move();
        HandleOffScreen();
    }

    protected virtual void Move()
    {
        // Move enemy to player
        if (!playerTransform || thePlayer.playerState == PlayerStats.PlayerState.IsDead || princess.isdead || enemy.currentHP <= 0 || chaseAfter == ChaseAfter.None) return;

        Vector3 moveDirection = transform.position - playerTransform.position;
        moveDirection.Normalize();

        if (knockbackDuration == 0)
        {
            // Move
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(playerTransform.position.x, spawnYoffset, playerTransform.position.z), currentSpeed * Time.deltaTime);
        }
        else
        {
            // Knockback
            transform.position += knockbackVelocity * Time.deltaTime;
            knockbackDuration = Mathf.Max(knockbackDuration - Time.deltaTime, 0);
        }
        
        if (moveDirection != Vector3.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(2 * rotationOffset * moveDirection, Vector3.up);
            transform.rotation = toRotation;
        }
    }

    public virtual void Knockback(Vector3 velocity, float duration)
    {
        if (knockbackDuration > 0 || enemy.enemyData.ResistToKnockback) return;
        
        knockbackVelocity = velocity;
        knockbackDuration = duration;
    }

    protected virtual void HandleOffScreen()
    {
        // If it becomes visible to the camera, remove it.
        if (mr.isVisible)
        {
            IsSpawnedOffScreen = false;
            return;
        }

        // Handle offscreen behavior
        switch (offScreenAction)
        {
            case OffScreenAction.none:
            default:
                break;
            case OffScreenAction.respawnAgain:
                if (SpawnManager.instance)
                {
                    transform.position = SpawnManager.GenerateSpawnPos(spawnYoffset);
                } 
                break;
            case OffScreenAction.despawn:
                if (!IsSpawnedOffScreen)
                {
                    Destroy(gameObject);
                }
                break;
        }
    }
}
