using UnityEngine;

/// <summary>
/// An interface that determines the player(s) to get hurt when called
/// </summary>
public interface IPlayerDamageable
{
    void TakeDamage(float damage);
}
