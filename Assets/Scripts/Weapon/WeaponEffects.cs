using UnityEngine;

// Used for spawned gameobjs such as projectiles from the weapons
public abstract class WeaponEffects : MonoBehaviour
{
    [HideInInspector] public PlayerStats owner;
    [HideInInspector] public Weapon weapon;

    public PlayerStats Owner { get { return owner; } }

    protected float damageAmount;
    protected bool isCrit;

    public void GetDamage()
    {
        weapon.GetActualDamage(out damageAmount, out isCrit);
    }
}
