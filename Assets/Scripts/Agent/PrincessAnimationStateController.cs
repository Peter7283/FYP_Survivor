using UnityEngine;

public class PrincessAnimationStateController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Animator animator;
    int isWalkingHash;
    void Start()
    {
        animator = GetComponent<Animator>();

        isWalkingHash = Animator.StringToHash("isWalking");
        animator.SetBool(isWalkingHash, true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
