using UnityEngine;
public class LaserAttack : IWeaponStrategy
{
    float cooldown = 0.9f;
    float damage = 10f;
    float range = 10f;

    public LaserAttack(float dmg, float cd = 0.9f) { damage = dmg; cooldown = cd; }
    public void Attack(Transform origin, Vector2 aim)
    {
        RaycastHit2D hit = Physics2D.Raycast(origin.position, aim, range);
        if (hit.collider != null)
        {
            var e = hit.collider.GetComponent<Enemy>();
            if (e != null) e.TakeDamage((int)damage);
        }
        GameEvents.OnPlaySound?.Invoke("laser_fire");
    }
    public float GetCooldown() => cooldown;
}
