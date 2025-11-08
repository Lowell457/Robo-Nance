using UnityEngine;
public class SwordAttack : IWeaponStrategy
{
    float cooldown = 0.5f;
    float damage = 25f;
    float range = 1.0f;
    public SwordAttack(float dmg, float cd = 0.5f) { damage = dmg; cooldown = cd; }
    public void Attack(Transform origin, Vector2 aim)
    {
        // melee simple: circle overlap
        Collider2D[] hits = Physics2D.OverlapCircleAll(origin.position + (Vector3)aim.normalized * range * 0.5f, range);
        foreach (var c in hits)
        {
            var e = c.GetComponent<Enemy>();
            if (e != null) e.TakeDamage((int)damage);
        }
        GameEvents.OnPlaySound?.Invoke("sword_swing");
    }
    public float GetCooldown() => cooldown;
}
