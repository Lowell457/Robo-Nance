using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHp = 50;
    int hp;
    public int scoreValue = 1;
    public float speed = 2f;
    Rigidbody2D rb;

    void Awake() { rb = GetComponent<Rigidbody2D>(); hp = maxHp; }

    public virtual void Init() { hp = maxHp; gameObject.SetActive(true); }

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
        // simple seek player
        if (PlayerControllerExists()) MoveTowardsPlayer();
    }
    bool PlayerControllerExists() => PlayerControllerInstance() != null;
    PlayerController PlayerControllerInstance() => FindObjectOfType<PlayerController>();
    void MoveTowardsPlayer()
    {
        var p = PlayerControllerInstance();
        Vector2 dir = (p.transform.position - transform.position).normalized;
        rb.velocity = dir * speed;
    }
}
