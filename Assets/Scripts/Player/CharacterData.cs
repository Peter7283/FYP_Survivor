using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "ScriptableObjs/Character Data")]
public class CharacterData : ScriptableObject
{
    [SerializeField]
    GameObject startingWeapon;
    public GameObject StartingWeapon { get => startingWeapon; private set => startingWeapon = value; }

    [System.Serializable]
    public struct Stats
    {
        public float maxHp, defence, healRate, moveSpeed;
        [Min(0)] public float projSpeed;
        [Min(0)] public float expGains;
        public float baseDamage;
        public int amount;
        // Display in % (e.g. 150% damage). Area is in % as it changes the transform.scale property
        [Min(1)] public float critDamage, area;
        // Display in % (e.g. 10% critChance)
        [Range(0, 1)] public float critChance, cooldown;

        public static Stats operator +(Stats firstStat, Stats secondStat)
        {
            firstStat.maxHp += secondStat.maxHp;
            firstStat.defence += secondStat.defence;
            firstStat.healRate += secondStat.healRate;
            firstStat.moveSpeed += secondStat.moveSpeed;
            firstStat.area += secondStat.area;
            firstStat.amount += secondStat.amount;
            firstStat.projSpeed += secondStat.projSpeed;
            firstStat.baseDamage += secondStat.baseDamage;
            firstStat.expGains += secondStat.expGains;
            firstStat.critDamage += secondStat.critDamage;
            firstStat.critChance += secondStat.critChance;
            // "Reduce cooldown by 10%"
            // Cooldown = Cooldown * 0.9
            firstStat.cooldown *= (1 - secondStat.cooldown);
            return firstStat;
        }

        public static Stats operator *(Stats firstStat, float multiplier)
        {
            firstStat.maxHp *= multiplier;
            firstStat.defence *= multiplier;
            firstStat.healRate *= multiplier;
            firstStat.moveSpeed *= multiplier;
            firstStat.area *= multiplier;
            firstStat.amount *= (int)Mathf.Round(multiplier);
            firstStat.projSpeed *= multiplier;
            firstStat.baseDamage *= multiplier;
            firstStat.expGains *= multiplier;
            firstStat.critDamage *= multiplier;
            firstStat.critChance *= multiplier;
            firstStat.cooldown *= multiplier;
            return firstStat;
        }
    }

    // Constructor
    public Stats stats = new()
    {
        maxHp = 100, defence = 0, healRate = 1, moveSpeed = 2, area = 1, amount = 0, projSpeed = 1, expGains = 1,
        baseDamage = 10, critDamage = 1.5f, critChance = 0.1f, cooldown = 1,
    };
}
