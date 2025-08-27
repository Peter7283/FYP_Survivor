using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeManager : MonoBehaviour
{
    [System.Serializable]
    public class InventorySlot
    {
        public PlayerItems playerItem;
        public Image itemIcon;

        public void Assign(PlayerItems assignedItem)
        {
            playerItem = assignedItem;
            if (playerItem is Weapon)
            {
                Weapon w = playerItem as Weapon;
                //itemIcon.enabled = true;
                //itemIcon.sprite = w.weaponData.Icon;
            }
        }

        public void Clear()
        {
            playerItem = null;
            //itemIcon.enabled = false;
            //itemIcon.sprite = null;
        }

        public bool isEmpty() { return playerItem == null; }
    }
    public List<InventorySlot> weaponSlots = new(1);

    [Header("UI Elements")]
    public List<WeaponData> availableWeaponsOptions = new();
    public List<PassiveData> availablePassivesOptions = new();
    public UIUpgradeWindow upgradeWindow;

    PlayerStats player;
    private void Start()
    {
        player = GetComponent<PlayerStats>();
    }

    // Find a type of weapon in current inventory
    public Weapon GetWeapon(WeaponData type)
    {
        foreach (InventorySlot slots in weaponSlots) {
            Weapon w = slots.playerItem as Weapon;
            if (w && w.weaponData == type) { return w; }
        }
        return null;
    }

    public bool RemoveWeapon(WeaponData data)
    {
        for (int i = 0; i < weaponSlots.Count; i++)
        {
            Weapon w = weaponSlots[i].playerItem as Weapon;
            if (w.weaponData == data)
            {
                weaponSlots[i].Clear();
                w.OnUnobtain();
                Destroy(w.gameObject);
                return true;
            }
        }

        return false;
    }
        
    public int AddWeapon(WeaponData weaponData, int extraVar = 0)
    {
 
        Type weaponType = Type.GetType(weaponData.behavior);

        if (weaponType != null)
        {
            GameObject go = new(weaponData.baseStats.name + "Weapon");
            Weapon spawnedWeapon = (Weapon)go.AddComponent(weaponType);
            spawnedWeapon.Initialize(weaponData);
            spawnedWeapon.OnObtain();
            spawnedWeapon.transform.SetParent(player.transform);
            spawnedWeapon.transform.localPosition = Vector3.zero;

            InventorySlot slot = new();
            slot.Assign(spawnedWeapon);
            weaponSlots.Add(slot);

            availableWeaponsOptions.Remove(weaponData);
            // Close the leveling up UI
            if (GameManager.instance != null && GameManager.instance.IsChoosingUpgrade) { 
                GameManager.instance.EndLevelUp();
            }
        }

        return -1;
    }

    // Stat upgrade options
    public int AddPassive(PassiveData passiveData, int multiplier) {

        player.Stats += (passiveData.baseStats.boost * passiveData.rarity[multiplier].multiplier);
        player.RecalculateStats();
        

        if (GameManager.instance != null && GameManager.instance.IsChoosingUpgrade)
        {
            GameManager.instance.EndLevelUp();
        }

        return -1;
    }

    public int AddGeneral(PlayerItemData data, int extraVar = 0)
    {
        if (data is WeaponData) return AddWeapon(data as WeaponData);
        if (data is PassiveData) return AddPassive(data as PassiveData, extraVar);
        return -1;
        
    }

    void ApplyUpgradeOptions()
    {
        List<PlayerItemData> availableUpgrades = new();
        List<PlayerItemData> allStatUpgrades = new(availablePassivesOptions);

        foreach (PlayerItemData data in allStatUpgrades) { 
            availableUpgrades.Add(data);
        }

        if (availableUpgrades.Count > 0) {
            upgradeWindow.SetUpgradeOptions(this, availableUpgrades, 4, "Loading tips..." , true);
        }
        else
        {
            if (GameManager.instance != null && GameManager.instance.IsChoosingUpgrade)
                GameManager.instance.EndLevelUp();
        }
    }

    void ApplyChestOptions()
    {
        List<PlayerItemData> availableWeapons = new();
        List<PlayerItemData> allWeapons = new(availableWeaponsOptions);

        foreach (PlayerItemData data in allWeapons)
        {
            availableWeapons.Add(data);
        }

        if (availableWeapons.Count > 0)
        {
            upgradeWindow.SetUpgradeOptions(this, availableWeapons, Mathf.Min(availableWeapons.Count, 3), "Loading tips...", true);
        }
        else
        {
            if (GameManager.instance != null && GameManager.instance.IsChoosingUpgrade)
                GameManager.instance.EndLevelUp();
        }
    }

    public void RemoveAndApplyUpgrades()
    {
        ApplyUpgradeOptions();
    }

    public void RemoveAndApplyChest()
    {
        ApplyChestOptions();
    }
}
