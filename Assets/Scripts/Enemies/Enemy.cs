using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHp = 50;
    protected int hp;
    public int scoreValue = 1;
    public float speed = 2f;
    public int contactDamage = 10;
    public float knockbackForce = 5f;

    protected Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        hp = maxHp;
    }

    public virtual void Init()
    {
        hp = maxHp;
        gameObject.SetActive(true);
    }

    public virtual void TakeDamage(int dmg)
    {
        hp -= dmg;
        if (hp <= 0) Die();
    }

    public virtual void Die()
    {
        GameManager.I.AddScore(scoreValue);

        if (EnemyPool.I != null)
            EnemyPool.I.Despawn(this);
        else
            gameObject.SetActive(false);
    }

    void Update()
    {
        if (PlayerControllerExists()) MoveTowardsPlayer();
    }

    protected bool PlayerControllerExists() => PlayerControllerInstance() != null;
    protected  PlayerController PlayerControllerInstance() => FindObjectOfType<PlayerController>();

    protected void MoveTowardsPlayer()
    {
        var p = PlayerControllerInstance();
        Vector2 dir = (p.transform.position - transform.position).normalized;
        rb.velocity = dir * speed;
    }

   
    void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(contactDamage);


            Vector2 dir = (player.transform.position - transform.position).normalized;
            player.ApplyKnockback(dir, knockbackForce);
        }
    }
}