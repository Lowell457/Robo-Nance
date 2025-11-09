using UnityEngine;
public class SwordAttack : IWeaponStrategy
{
    float cooldown = 0.5f;
    float damage = 25f;
    float range = 1.0f;
    GameObject slashPrefab;

    public SwordAttack(float dmg, GameObject slashPrefab, float cd = 0.5f)
    {
        damage = dmg;
        cooldown = cd;
        this.slashPrefab = slashPrefab;
    }
    public void Attack(Transform origin, Vector2 aim)
    {
        // spawn slash effect
        if (slashPrefab != null)
        {
            var slash = GameObject.Instantiate(slashPrefab, origin.position + (Vector3)aim.normalized * range * 0.5f, Quaternion.identity);
            slash.transform.right = aim;
        }

        // melee hit detection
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