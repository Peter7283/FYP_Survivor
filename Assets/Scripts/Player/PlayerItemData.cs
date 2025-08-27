using UnityEngine;

public abstract class PlayerItemData : ScriptableObject
{
    public Sprite Icon;

    public abstract PlayerItems.GeneralData GetData(int level);

    public abstract int GenerateRarity(float rolledValue);

    public abstract string GetDescription();
}
