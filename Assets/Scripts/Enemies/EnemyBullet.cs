using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 6f;
    public float lifetime = 3f;
    public int damage = 10;
    public float knockbackForce = 6f;

    private Vector2 direction;

    public void Init(Vector2 dir)
    {
        direction = dir.normalized;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeDamage(damage);
                Vector2 knockbackDir = (other.transform.position - transform.position).normalized;
                player.ApplyKnockback(knockbackDir, knockbackForce);
            }
            Destroy(gameObject);
        }
        else
        {
        
            if (!other.CompareTag("Enemy") && !other.CompareTag("EnemyBullet"))
            {
                Destroy(gameObject);
            }
        }
    }
}