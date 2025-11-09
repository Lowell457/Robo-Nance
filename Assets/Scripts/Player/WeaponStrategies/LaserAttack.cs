using UnityEngine;

public class LaserAttack : IWeaponStrategy
{
    float damage;
    float cooldown;
    float range;

    // Reference to your prefab with SpriteRenderer + LaserBeamVisual
    GameObject laserPrefab;

    public LaserAttack(GameObject prefab, float dmg = 10f, float cd = 0.9f, float rng = 10f)
    {
        laserPrefab = prefab;
        damage = dmg;
        cooldown = cd;
        range = rng;
    }

    public void Attack(Transform origin, Vector2 aim)
    {
        Vector2 dir = aim.normalized;
        Vector2 start = (Vector2)origin.position + dir * 0.5f; // start a bit in front of the player
        Vector2 end = start + dir * range;

        RaycastHit2D hit = Physics2D.Raycast(start, dir, range);
        if (hit.collider != null)
        {
            end = hit.point;

            var e = hit.collider.GetComponent<Enemy>();
            if (e != null)
                e.TakeDamage((int)damage);
        }

        // Spawn the beam visual
        if (laserPrefab != null)
        {
            var beamObj = GameObject.Instantiate(laserPrefab);
            var beam = beamObj.GetComponent<LaserBeamVisual>();
            beam.Initialize(start, end);
        }
        else
        {
            Debug.LogWarning("LaserAttack: Missing laserPrefab!");
        }

        GameEvents.OnPlaySound?.Invoke("laser_fire");
    }

    public float GetCooldown() => cooldown;
}
