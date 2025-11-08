using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    Rigidbody2D rb;
    BulletData data;
    float lifeTimer;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }

    public void Initialize(Vector2 pos, Vector2 dir, BulletData data)
    {
        transform.position = pos;
        transform.rotation = Quaternion.FromToRotation(Vector3.right, dir);
        this.data = data;
        lifeTimer = data.lifetime;
        rb.velocity = dir * data.speed;
        // set sprite from data if applicable
        var sr = GetComponent<SpriteRenderer>();
        if (sr && data.sprite) sr.sprite = data.sprite;
    }

    void Update()
    {
        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0) BulletPool.I.Despawn(this);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        var e = col.GetComponent<Enemy>();
        if (e != null) { e.TakeDamage(data.baseDamage); BulletPool.I.Despawn(this); }
    }
}
