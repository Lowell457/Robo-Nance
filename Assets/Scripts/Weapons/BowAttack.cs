using UnityEngine;
public class BowAttack : IWeaponStrategy
{
    float cooldown = 0.35f;
    WeaponType config;
    public BowAttack(WeaponType config)
    {
        this.config = config;
        cooldown = config.cooldown;
    }

    public void Attack(Transform origin, Vector2 aim)
    {
        var b = BulletPool.I.Spawn();
        b.Initialize(origin.position, aim.normalized, config.bulletData);
        GameEvents.OnPlaySound?.Invoke("bow_shot");
    }

    public float GetCooldown() => cooldown;
}
