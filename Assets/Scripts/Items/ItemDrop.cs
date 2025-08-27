using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    [System.Serializable]
    public class Drops 
    {
        public string itemName;
        public GameObject itemPrefab;
        public float dropRate = 100f;
    }

    public List<Drops> drops;
    [NonSerialized] public bool isAcitve;

    Drops guarenteedDrop;
    List <Drops> possibleDrops = new();
    public void OnDeath()
    {
        if (!isAcitve) return;

        foreach (Drops rate in drops)
        {
            float randomNumber = UnityEngine.Random.Range(0f, 100f);

            // If 100% guarentee will drop
            if (rate.dropRate == 100f && rate.itemPrefab != null) guarenteedDrop = rate;
            else
            {
                if (randomNumber <= rate.dropRate)
                {
                    possibleDrops.Add(rate);
                }
            }
            
        }

        if (possibleDrops.Count > 0)
        {
            guarenteedDrop = possibleDrops[UnityEngine.Random.Range(0, possibleDrops.Count - 1)];
        }

        Instantiate(guarenteedDrop.itemPrefab, transform.position, Quaternion.identity);
    }
}
