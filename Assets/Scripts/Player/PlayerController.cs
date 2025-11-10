using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public int maxHealth = 100;
    public int health;
    public float speed = 5f;
    public GameObject swordSlashPrefab;
    public GameObject laserBeamPrefab;
    public WeaponType bowData;
    public WeaponType laserData;

    public Vector2 MovementInput { get; private set; }
    public bool AttackPressed { get; private set; }

    Rigidbody2D rb;
    public PlayerStateMachine stateMachine;
    IWeaponStrategy currentWeapon;
    float attackTimer;

    public GameObject bowVisual;
    public GameObject laserVisual;

    private enum WeaponKind { Sword, Bow, Laser }
    private WeaponKind currentKind = WeaponKind.Sword;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = maxHealth;
        stateMachine = new PlayerStateMachine();
    }

    void Start()
    {
        currentWeapon = new SwordAttack(25f, swordSlashPrefab);
        currentKind = WeaponKind.Sword;
        UpdateWeaponVisual();
        stateMachine.ChangeState(new IdleState(this, stateMachine));
    }

    void Update()
    {
        if (GameManager.I.stateMachine.Current is PlayingState)
        {
            ReadInput();
            if (attackTimer > 0) attackTimer -= Time.deltaTime;
            stateMachine.Tick();
        }
        else
        {
            rb.velocity = Vector2.zero;
        }


        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            currentWeapon = new SwordAttack(25f, swordSlashPrefab);
            currentKind = WeaponKind.Sword;
            UpdateWeaponVisual();
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            currentWeapon = new BowAttack(bowData);
            currentKind = WeaponKind.Bow;
            UpdateWeaponVisual();
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            currentWeapon = new LaserAttack(laserBeamPrefab, 15f, 0.9f, 12f);
            currentKind = WeaponKind.Laser;
            UpdateWeaponVisual();
        }

        RotateWeaponVisual();
    }

    void ReadInput()
    {
        MovementInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        AttackPressed = Input.GetButtonDown("Fire1");

        if (Input.GetKeyDown(KeyCode.R)) GameManager.I.rewindSystem.StartRewind();
        if (Input.GetKeyUp(KeyCode.R)) GameManager.I.rewindSystem.StopRewind();
    }

    public void HandleMovement()
    {
        rb.velocity = MovementInput * speed;
    }

    public void PerformAttack()
    {
        if (attackTimer > 0) return;

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0;
        Vector2 aim = ((Vector2)mouseWorld - (Vector2)transform.position);
        currentWeapon.Attack(transform, aim);
        attackTimer = currentWeapon.GetCooldown();
    }


    public void TakeDamage(int dmg)
    {
        if (health <= 0) return; 

        health -= dmg;
        GameManager.I.PlayerDamaged(health);
        UIManager.I.UpdateHealth(health);

        if (health <= 0)
        {
            stateMachine.ChangeState(new DeadState(this, stateMachine));
            OnDeath();
        }
    }

    public void Heal(int dmg)
    {
        health = Mathf.Min(maxHealth, health + dmg);
        UIManager.I.UpdateHealth(health);
    }

    public void OnDeath()
    {
        rb.velocity = Vector2.zero;
        
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 1f);
    }

    void UpdateWeaponVisual()
    {
        if (bowVisual) bowVisual.SetActive(currentKind == WeaponKind.Bow);
        if (laserVisual) laserVisual.SetActive(currentKind == WeaponKind.Laser);
    }

    void RotateWeaponVisual()
    {
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = (mouseWorld - transform.position);
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        if (bowVisual && bowVisual.activeSelf)
        {
            bowVisual.transform.rotation = Quaternion.Euler(0, 0, angle);
            bowVisual.transform.localPosition = dir.normalized * 0.5f;
        }

        if (laserVisual && laserVisual.activeSelf)
        {
            laserVisual.transform.rotation = Quaternion.Euler(0, 0, angle);
            laserVisual.transform.localPosition = dir.normalized * 0.5f;
        }
    }
    public void ApplyKnockback(Vector2 dir, float force)
    {

        rb.velocity = Vector2.zero;
        rb.AddForce(dir * force, ForceMode2D.Impulse);
    }
}
