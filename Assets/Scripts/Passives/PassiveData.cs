using UnityEngine;

[CreateAssetMenu(fileName ="Passive Data", menuName = "ScriptableObjs/Passive Data")]
public class PassiveData : PlayerItemData
{
    public PassiveUpgrades.Modifier baseStats;
    public PassiveUpgrades.Multiplier[] rarity;

    public override PlayerItems.GeneralData GetData(int level)
    {
        if (level < rarity.Length)
        {
            PassiveUpgrades.Modifier temp = new()
            {
                boost = baseStats.boost * rarity[level].multiplier,
                description = baseStats.description + " " + rarity[level].description,
                name = baseStats.name,
                defaultColor = rarity[level].rarityColor,
            };
            return temp;
        }

        Debug.LogWarning(string.Format("No stats are configured for level {0}", level));
        return new PassiveUpgrades.Modifier();
    }

    public override int GenerateRarity(float rolledValue)
    {
        int rarityValue = rarity.Length;
        for (int i = 0; i < rarity.Length; i++) {
            if (rolledValue < rarity[i].obtainChance) return i;
        }
        return rarityValue;
    }

    public Color GetColor(int level)
    {
        return rarity[level].rarityColor;
    }

    public string GetSimpleData()
    {
        return baseStats.description;
    }

    public override string GetDescription()
    {
        return baseStats.description;
    }
}
