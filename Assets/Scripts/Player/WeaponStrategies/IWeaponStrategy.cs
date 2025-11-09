using UnityEngine;
public interface IWeaponStrategy
{
    void Attack(Transform origin, Vector2 aim);
    float GetCooldown();
}
