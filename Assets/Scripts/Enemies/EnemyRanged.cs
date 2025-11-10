using UnityEngine;

public class EnemyRanged : Enemy
{
    public GameObject bulletPrefab;     
    public float shootCooldown = 2f;   
    public float bulletSpeed = 6f;     
    float shootTimer;

    public override void Init()
    {
        base.Init();
        shootTimer = shootCooldown;
    }

    void Update()
    {
        if (!PlayerControllerExists()) return;

        shootTimer -= Time.deltaTime;

        var player = PlayerControllerInstance();
        Vector2 dir = (player.transform.position - transform.position).normalized;

       
        rb.velocity = dir * (speed * 0.5f);

        if (shootTimer <= 0f)
        {
            Shoot(dir);
            shootTimer = shootCooldown;
        }
    }

    void Shoot(Vector2 dir)
    {
        if (bulletPrefab == null) return;

        var bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        var b = bullet.GetComponent<EnemyBullet>();
        if (b != null)
            b.Init(dir);
    }
}