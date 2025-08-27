using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody rb;
    Vector3 moveDirection;
    PlayerStats player;
    [SerializeField] private GameObject mobileControls;
    private MobileControls controls;
    private Vector2 movementInput;
    private bool isRunning;

    public enum MoveState
    {
        Idle,
        Walking,
        Running
    }
    public MoveState moveState = MoveState.Idle;

    private void Awake()
    {
        controls = new MobileControls();
        controls.Player.Move.performed += ctx => movementInput = ctx.ReadValue<Vector2>();
        controls.Player.Move.canceled += ctx => movementInput = Vector2.zero;
        controls.Player.Run.performed += ctx => isRunning = true;
        controls.Player.Run.canceled += ctx => isRunning = false;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        player = GetComponent<PlayerStats>();
        if (mobileControls != null)
        {
            mobileControls.SetActive(Application.platform == RuntimePlatform.Android);
        }
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Disable();
    }

    private void Update()
    {
        GetPlayerInput();
    }

    private void FixedUpdate()
    {
        Move();
    }

    void GetPlayerInput()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            moveDirection = new Vector3(movementInput.x, 0, movementInput.y);
        }
        else
        {
            float moveX = Input.GetAxisRaw("Horizontal");
            float moveZ = Input.GetAxisRaw("Vertical");

            moveDirection = new Vector3(moveX, 0, moveZ);
        }

        moveDirection.Normalize();

        // Set state
        if (moveDirection != Vector3.zero)
        {
            if (Application.platform == RuntimePlatform.Android) // HIGHLIGHT
            {
                moveState = isRunning ? MoveState.Running : MoveState.Walking; // HIGHLIGHT
            } // HIGHLIGHT
            else
            {
                moveState = Input.GetKey(KeyCode.LeftShift) ? MoveState.Running : MoveState.Walking;
            }
        }
        else moveState = MoveState.Idle;
    }

    void Move()
    {
        int runningSpeed = 0;
        if (moveState == MoveState.Running) { runningSpeed = 2; }
        transform.position += Time.deltaTime * (player.Stats.moveSpeed + runningSpeed) * moveDirection;

        // Rotate player obj to face towards the direction
        if (moveDirection != Vector3.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Lerp(transform.rotation, toRotation, Time.deltaTime * 6);
        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.TryGetComponent(out CollectibleItems item))
        {
            item.SetTarget(transform, player, 10, 0.5f);
            item.Collect();
        }
    }

    public Vector3 GetMoveDirection()
    {
        return moveDirection;
    }
}