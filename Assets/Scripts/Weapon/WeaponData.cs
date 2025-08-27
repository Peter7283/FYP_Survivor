using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "ScriptableObjs/Weapon Data")]
public class WeaponData : PlayerItemData
{
    [HideInInspector] public string behavior;

    public Weapon.Stats baseStats;

    public override PlayerItems.GeneralData GetData(int level)
    {
        // Unused
        return baseStats;
    }

    public override int GenerateRarity(float rolledvalue)
    {
        return 0;
    }

    public override string GetDescription()
    {
        return baseStats.description;
    }
}
