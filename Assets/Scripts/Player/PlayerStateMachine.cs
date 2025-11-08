using UnityEngine;

public class PlayerStateMachine
{
    public PlayerState Current { get; private set; }
    public void ChangeState(PlayerState next)
    {
        Current?.Exit();
        Current = next;
        Current?.Enter();
    }
    public void Tick() => Current?.Tick();
}

public abstract class PlayerState
{
    protected PlayerController player;
    protected PlayerStateMachine machine;
    public PlayerState(PlayerController p, PlayerStateMachine m) { player = p; machine = m; }
    public virtual void Enter() { }
    public virtual void Tick() { }
    public virtual void Exit() { }
}

public class IdleState : PlayerState
{
    public IdleState(PlayerController p, PlayerStateMachine m) : base(p, m) { }
    public override void Tick()
    {
        if (player.MovementInput.sqrMagnitude > 0.01f) machine.ChangeState(new MoveState(player, machine));
        if (player.AttackPressed) machine.ChangeState(new AttackState(player, machine));
    }
}

public class MoveState : PlayerState
{
    public MoveState(PlayerController p, PlayerStateMachine m) : base(p, m) { }
    public override void Tick()
    {
        player.HandleMovement();
        if (player.MovementInput.sqrMagnitude < 0.01f) machine.ChangeState(new IdleState(player, machine));
        if (player.AttackPressed) machine.ChangeState(new AttackState(player, machine));
    }
}

public class AttackState : PlayerState
{
    public AttackState(PlayerController p, PlayerStateMachine m) : base(p, m) { }
    public override void Enter() { player.PerformAttack(); }
    public override void Tick() { machine.ChangeState(new IdleState(player, machine)); }
}

public class DeadState : PlayerState
{
    public DeadState(PlayerController p, PlayerStateMachine m) : base(p, m) { }
    public override void Enter() { player.OnDeath(); }
}
