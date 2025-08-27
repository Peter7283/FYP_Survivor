using UnityEngine;

public class WizardAnimationStateController : MonoBehaviour
{
    Animator animator;
    int isWalkingHash;
    int isRunningHash;
    PlayerMovement player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        player = GetComponentInParent<PlayerMovement>();
        isWalkingHash = Animator.StringToHash("isWalking");
        isRunningHash = Animator.StringToHash("isRunning");
    }

    // Update is called once per frame
    void Update()
    {
        // Modified: Simplified to use moveState for all platforms
        if (player.moveState == PlayerMovement.MoveState.Walking) // HIGHLIGHT
        {
            animator.SetBool(isWalkingHash, true); // HIGHLIGHT
        } // HIGHLIGHT

        if (player.moveState == PlayerMovement.MoveState.Idle) // HIGHLIGHT
        {
            animator.SetBool(isWalkingHash, false); // HIGHLIGHT
        } // HIGHLIGHT

        animator.SetBool(isRunningHash, player.moveState == PlayerMovement.MoveState.Running); // HIGHLIGHT
    }
}