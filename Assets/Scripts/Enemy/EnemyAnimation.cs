using UnityEngine;
using static EnemyStats;

[RequireComponent (typeof(EnemyStats))]
public class EnemyAnimation : MonoBehaviour
{
    private Animator animator;
    private EnemyStats enemyStats;
    int isWalkingHash;
    int isAttackingHash;
    int isDeadHash;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        enemyStats = GetComponent<EnemyStats>();
    }

    void Start()
    {
        isWalkingHash = Animator.StringToHash("isWalking");
        isAttackingHash = Animator.StringToHash("isAttacking");
        isDeadHash = Animator.StringToHash("isDead");
        animator.SetBool(isWalkingHash, true);
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetBool(isAttackingHash, enemyStats.CurrentEnemyState == EnemyState.IsAttacking);
        animator.SetBool(isDeadHash, enemyStats.CurrentEnemyState == EnemyState.IsDead);

        if (enemyStats.CurrentEnemyState == EnemyState.IsMoving) animator.SetBool(isWalkingHash, true);
    }
}
