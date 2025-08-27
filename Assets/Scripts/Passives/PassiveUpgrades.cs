using UnityEngine;

public class PassiveUpgrades : PlayerItems
{
    public PassiveData passiveData;
    [SerializeField] CharacterData.Stats currentUpgrades;

    [System.Serializable]
    public class Modifier: GeneralData
    {
        public CharacterData.Stats boost;
    }

    [System.Serializable]
    public struct Multiplier
    {
        public string rarityTitle;
        public string description;
        public float multiplier;
        public Color rarityColor;
        [Range(0, 1)] public float obtainChance;
    }

    public virtual void Initialize(PassiveData passiveData)
    {
        base.Initialize(passiveData);
        this.passiveData = passiveData;
        currentUpgrades = passiveData.baseStats.boost;
    }

    public virtual CharacterData.Stats GetUpgrades()
    {
        return currentUpgrades;
    }

    public override void OnObtain()
    {
        base.OnObtain();
    }
}
