using UnityEngine;

[CreateAssetMenu(fileName = "EnemyScriptableObj", menuName = "ScriptableObjs/Enemy")]
public class EnemyScriptableObj : ScriptableObject
{
    // Basic stats
    [SerializeField]
    float movementSpeed;
    public float MovementSpeed { get => movementSpeed; private set => movementSpeed = value; }

    [SerializeField]
    float maxHP;
    public float MaxHP { get => maxHP; private set => maxHP = value; }

    [SerializeField]
    float attackDmg;
    public float AttackDmg { get => attackDmg; private set => attackDmg = value; }

    [SerializeField]
    bool resistToKnockback;
    public bool ResistToKnockback { get => resistToKnockback; private set => resistToKnockback = value;}
}
