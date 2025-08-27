using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float dmg, Vector3 source, float force = 5f, float duration = 0.2f);

    void Kill();
}
