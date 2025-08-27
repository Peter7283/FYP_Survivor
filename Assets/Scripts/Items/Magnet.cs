using UnityEngine;

public class Magnet : CollectibleItems
{
    protected override void CollectEffect()
    {
        base.CollectEffect();
        var allItems = FindObjectsByType<CollectibleItems>(FindObjectsSortMode.None);
        foreach (var item in allItems)
        {
            if (transform.parent == item.transform.parent && item.expValue > 0) { 
                item.SetTarget(targetTransform, target, attractSpeed, 1);
            }
        }
    }
    
    protected override void PlaySFX()
    {
    }
}
