using UnityEngine;

public class EnemyTank : Enemy
{
    public override void Init()
    {
        // Ajustamos atributos para hacerlo más fuerte
        maxHp = 200;
        speed = 1.2f;
        contactDamage = 25;
        knockbackForce = 8f;

        base.Init();
    }

    void Update()
    {
        if (PlayerControllerExists())
        {
            MoveTowardsPlayer();
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeDamage(contactDamage);

                Vector2 knockbackDir = (other.transform.position - transform.position).normalized;
                player.ApplyKnockback(knockbackDir, knockbackForce);
            }
        }
    }
}
