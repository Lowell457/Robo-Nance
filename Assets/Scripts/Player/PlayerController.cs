using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public int maxHealth = 100;
    public int health;
    public float speed = 5f;

    public Vector2 MovementInput { get; private set; }
    public bool AttackPressed { get; private set; }

    Rigidbody2D rb;
    public PlayerStateMachine stateMachine;
    IWeaponStrategy currentWeapon;
    float attackTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = maxHealth;
        stateMachine = new PlayerStateMachine();
    }

    void Start()
    {
        // default weapon from some factory/config
        currentWeapon = new SwordAttack(25f);
        stateMachine.ChangeState(new IdleState(this, stateMachine));
    }

    void Update()
    {
        ReadInput();
        if (attackTimer > 0) attackTimer -= Time.deltaTime;
        stateMachine.Tick();

        // swap weapons by keys (example)
        if (Input.GetKeyDown(KeyCode.Alpha1)) currentWeapon = new SwordAttack(25f);
        if (Input.GetKeyDown(KeyCode.Alpha2)) currentWeapon = new BowAttack(Resources.Load<WeaponType>("SO/Bow"));
        if (Input.GetKeyDown(KeyCode.Alpha3)) currentWeapon = new LaserAttack(15f);
    }

    void ReadInput()
    {
        MovementInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        AttackPressed = Input.GetButtonDown("Fire1");
        // rewind key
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
        Vector2 aim = (Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position);
        currentWeapon.Attack(transform, aim);
        attackTimer = currentWeapon.GetCooldown();
    }

    public void TakeDamage(int dmg)
    {
        health -= dmg;
        GameManager.I.PlayerDamaged(health);
        if (health <= 0) stateMachine.ChangeState(new DeadState(this, stateMachine));
    }

    public void OnDeath()
    {
        rb.velocity = Vector2.zero;
        // play death, disable input, etc.
    }

    void OnDrawGizmosSelected()
    {
        // optional: draw melee range etc.
    }
}
