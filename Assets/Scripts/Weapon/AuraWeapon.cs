using UnityEngine;

public class AuraWeapon : Weapon
{
    protected Aura currentAura;

    protected override void Update() {}

    public override void OnObtain()
    {
        if (currentStats.auraPrefab)
        {
            if (currentAura) Destroy(currentAura);
            currentAura = Instantiate(currentStats.auraPrefab, transform);
            currentAura.weapon = this;
            currentAura.owner = owner;
            
            // Scale the size of the aura based on the area stats
            float area = GetArea();
            currentAura.transform.localScale = new Vector3(area, area, area);
        }
    }
}
